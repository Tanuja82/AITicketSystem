using AITicketingSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Web.Mvc;

namespace AITicketingSystem.Controllers
{
    public class TicketController : Controller
    {
        // GET: Ticket
       
            string cs = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Ticket t)
        {
            
            if (t.Issue.ToLower().Contains("password"))
            {
                t.Category = "Access";
                t.Department = "IT";
                t.Status = "Resolved";
                t.Response = "Reset your password using 'Forgot Password'.";
            }
            else if (t.Issue.ToLower().Contains("salary"))
            {
                t.Category = "Billing";
                t.Department = "Finance";
                t.Status = "Assigned";
                t.Response = "Forwarded to Finance team.";
            }
            else
            {
                t.Category = "Other";
                t.Department = "Support";
                t.Status = "Assigned";
                t.Response = "Assigned to support team.";
            }

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "INSERT INTO Tickets VALUES(@Name,@Email,@Issue,@Category,@Department,@Status,@Response)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", t.Name);
            cmd.Parameters.AddWithValue("@Email", t.Email);
            cmd.Parameters.AddWithValue("@Issue", t.Issue);
            cmd.Parameters.AddWithValue("@Category", t.Category);
            cmd.Parameters.AddWithValue("@Department", t.Department);
            cmd.Parameters.AddWithValue("@Status", t.Status);
            cmd.Parameters.AddWithValue("@Response", t.Response);

            cmd.ExecuteNonQuery();
            con.Close();

            ViewBag.Message = t.Response;

            return View();

        }
        public ActionResult List()
        {
            List<AITicketingSystem.Models.Ticket> list = new List<AITicketingSystem.Models.Ticket>();

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "SELECT * FROM Tickets";
            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new AITicketingSystem.Models.Ticket
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"].ToString(),
                    Issue = dr["Issue"].ToString(),
                    Status = dr["Status"].ToString()
                });
            }

            con.Close();

            return View(list);
        }
    }
}
