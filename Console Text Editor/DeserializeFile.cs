using System.IO;
using System.Xml.Serialization;

namespace Console_Text_Editor
{
    public class DeserializeFile
    {
        public static UserTextsMemento DeserializeXML(string path = "UserTexts.xml")
        {
            XmlSerializer xml = new(typeof(UserTextsMemento));
            using (FileStream fs = new(path, FileMode.Open))
            {
                return (UserTextsMemento)xml.Deserialize(fs);
            }
        }
    }
}
