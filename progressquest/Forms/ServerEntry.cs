namespace progressquest.Forms
{
    /// <summary>
    /// 服务器条目
    /// </summary>
    public class ServerEntry
    {
        public string Name { get; set; } = "";
        public string Host { get; set; } = "";
        public string Description { get; set; } = "";
        
        public override string ToString()
        {
            return Name;
        }
    }
}
