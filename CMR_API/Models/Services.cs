namespace CMR_API.Models
{
    public class ServiceResponse<T>
    {
        public T Data { get; set; }
        public bool Success { get; set; }
        public String Message { get; set; }
    }


    public class GeneralData
    {
        public DateTime? CreatedOn { get; set; }
        public DateTime? LastModified { get; set; }

    }

}
