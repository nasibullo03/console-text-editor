using System.IO;
using System.Xml.Serialization;

namespace Console_Text_Editor
{
    public class SerializeFile
    {
        public static void SerializeXML(UserTextsMemento texts, string path = "UserTexts.xml")
        {
            XmlSerializer xml = new(typeof(UserTextsMemento));
            using (FileStream fs = new(path, FileMode.Create))
            {
                xml.Serialize(fs, texts);
            }
        }
    }
}
