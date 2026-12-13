namespace qrcoded.Models.OtherAPIs.Applicants
{
    public class Applicants
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateOnly BirthDate { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Snils { get; set; }
        //не видно!!
        public string PassportSeries { get; set; }
        //не видно!!
        public string PassportIssued { get; set; }
        public DateOnly PassportIssuedDate { get; set; }
        public string EducationBase { get; set; }
        //не видно!!
        public string PreviousSchoolNumber { get; set; }
        //не видно!!
        public string CertificateNumber { get; set; }
        public string CertificateIssueDate { get; set; }
        public string AverageCertificateGrade { get; set; }
        public string UpdatedAt { get; set; }

    }
}
