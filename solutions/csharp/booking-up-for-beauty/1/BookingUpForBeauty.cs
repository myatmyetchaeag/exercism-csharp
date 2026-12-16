static class Appointment
{
    public static DateTime Schedule(string appointmentDateDescription)
    {
        if(DateTime.TryParse(appointmentDateDescription, out DateTime parsedDate)){
             return parsedDate;
        }

        return new DateTime();
    }

    public static bool HasPassed(DateTime appointmentDate) => appointmentDate < DateTime.Now;

    public static bool IsAfternoonAppointment(DateTime appointmentDate) => appointmentDate.Hour >= 12 && appointmentDate.Hour < 18;

    public static string Description(DateTime appointmentDate) => "You have an appointment on " + appointmentDate.ToString("M/d/yyyy h:mm:ss tt") + ".";

    public static DateTime AnniversaryDate() {
        DateTime original = new DateTime(2019, 9, 15, 0, 0, 0);

        return original.AddYears(DateTime.Now.Year - original.Year);
    }
}
