namespace TestTask.Application.DTOs;

public class UploadFileDto
{
    public string FileName { get; set; } = string.Empty;
    public int RowCount { get; set; }
    public DateTime MinDate { get; set; }
    public DateTime MaxDate { get; set; }
}