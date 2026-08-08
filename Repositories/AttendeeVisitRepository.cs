using Check_in_Monitoring_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Check_in_Monitoring_System.Repositories
{
    public class AttendeeVisitRepository
    {
        private static List<AttendeeVisit> attendees = new List<AttendeeVisit>();

        public List<AttendeeVisit> GetAll()
        {
            return attendees;
        }

        public void Add(AttendeeVisit attendee)
        {
            attendee.Id = attendees.Count + 1;
            attendee.CheckInTime = DateTime.Now;
            attendee.Status = "Present";
            attendees.Add(attendee);
        }

        public AttendeeVisit? GetById(int id)
        {
            return attendees.FirstOrDefault(a => a.Id == id);
        }

        public void Update(AttendeeVisit updated)
        {
            var attendee = GetById(updated.Id);
            if (attendee != null)
            {
                attendee.FirstName = updated.FirstName;
                attendee.LastName = updated.LastName;
                attendee.Organization = updated.Organization;
                attendee.ContactNumber = updated.ContactNumber;
                attendee.Email = updated.Email;
                attendee.EventName = updated.EventName;
                attendee.Notes = updated.Notes;
            }
        }

        public void CheckOut(int id)
        {
            var attendee = GetById(id);
            if (attendee != null)
            {
                attendee.CheckOutTime = DateTime.Now;
                attendee.Status = "Left Event";
            }
        }

        public List<AttendeeVisit> Search(string? query)
        {
            if (string.IsNullOrEmpty(query))
                return attendees;

            return attendees.Where(a =>
                a.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                a.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                a.TicketNumber.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                a.EventName.Contains(query, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}