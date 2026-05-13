using System.Collections.Generic;

public class BaseReport
{
    public string title;
    public List<string> headers;
    public List<List<string>> data;

    public BaseReport(string t, List<string> h, List<List<string>> d)
    {
        title = t;
        headers = h;
        data = d;
    }
}