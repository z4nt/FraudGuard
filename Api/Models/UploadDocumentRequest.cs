namespace Api.models;

public  class UploadDocumentRequest
{
    public string FileBase64 {get ; set;} = string.Empty;    
    public string FileName {get; set;} = string.Empty;
}
