namespace DoctorAppointApp.Models
{
    public class DocAppointDto
    {
        public int Id { get; set; } //Doctor's Id
        public string? Name { get; set; } //Doctror's Name

        public decimal FeesPerHour { get; set; } //Doctor's Fees per hour (decimal for precision)

        public string? MobileNumber { get; set; } //Mobile Number with validation

        public int Experience { get; set; } // Years of Experience

        public string? Speciality { get; set; } //Doctor's Speciality

        public string? Code { get; set; } //Unique Code for Doctor

        public int AppointmentId { get; set; } //Appointment Id

        public decimal RemainingFees { get; set; } //Remaining Fees for the appointment

        public double TotalAppointmentTime { get; set; } //Total Appointment Time in hours
    }
}
