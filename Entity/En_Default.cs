namespace Prishusoft_Api.Entity
{
    public class En_Default
    {
        public Int32 Id { get; set; }
        public string Firstname { get; set; }
        public string? Lastname { get; set; }
        public string EmailAddress { get; set; }
        public string? Phonenumber { get; set; }
        public Int32 DesignationIdRef { get; set; }
        public Int32 GradeIdref { get; set; }

        public IFormFile? File { get; set; }
        public En_EmployeeDocument? Document { get; set; }
    }
    public class En_getparameter
    {
        public string? Param1 { get; set; }
        public string? Param2 { get; set; }
        public string? Param3 { get; set; }
    }

    public class En_EmployeeDocument
    {
        public int DocumentId { get; set; }
        public int EmployeeId { get; set; }
        public string? DocumentName { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
    }

}
