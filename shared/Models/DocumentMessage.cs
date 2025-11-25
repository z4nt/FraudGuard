namespace shared.models
{
    public class DocumentMessage
    {
        public string DocumentId {get; set;} = Guid.NewGuid().ToString();
        public string FileBase64 {get; set;} = string.Empty;
        public string FileName {get; set;} = string.Empty;
        public DateTime UploadedAt {get; set;} = DateTime.UtcNow;

    }    



}