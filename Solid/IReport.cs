using System.Collections.Generic;

public interface IReport
{
    void GenerateContent();
    void Export();
    object GetReportData();  
}