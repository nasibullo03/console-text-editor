using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Console_Text_Editor
{
    [Serializable]
    public class UserTextsMemento : IMemento
    {
        [XmlArray("texts")]
        [XmlArrayItem("item")]
        public List<UserText> TextsList { get; set; } = new List<UserText>();

        public UserTextsMemento() { }

        public UserTextsMemento(IEnumerable<UserText> textsList)
        {
            TextsList = (textsList ?? Enumerable.Empty<UserText>())
                .Select(t => new UserText
                {
                    AddedText = t.AddedText,
                    DateOfCreation = t.DateOfCreation,
                    DateOfChange = t.DateOfChange
                })
                .ToList();
        }

        public List<UserText> GetTexts() => TextsList;
    }

    [Serializable]
    public class UserText
    {
        [XmlElement("text")]
        public string AddedText { get; set; }

        [XmlElement("date_of_creation")]
        public string DateOfCreation { get; set; }

        [XmlElement("date_of_change")]
        public string DateOfChange { get; set; }

        public UserText() { }

        public UserText(string AddedText)
        {
            this.AddedText = AddedText;
            var now = $"{DateTime.Now}";
            DateOfCreation = now;
            DateOfChange = now;
        }
    }

    public class UserTexts
    {
        private List<UserText> userTexts = new List<UserText>();

        public UserTexts(List<UserText> userTexts) => this.userTexts = userTexts ?? new List<UserText>();

        public void EditTexts(string appendedText)
        {
            if (string.IsNullOrEmpty(appendedText))
            {
                return;
            }

            foreach (UserText text in userTexts)
            {
                text.AddedText += appendedText;
                text.DateOfChange = $"{DateTime.Now}";
            }
        }

        public void GetTexts()
        {
            foreach (UserText userText in userTexts)
            {
                Console.WriteLine(
                    $"Text : '{userText.AddedText}'\nDate of creation : {userText.DateOfCreation}\nDate of change : {userText.DateOfChange}");
            }
        }

        public UserTextsMemento Save() => new(userTexts);

        public void Restore(IMemento memento)
        {
            if (memento == null)
            {
                return;
            }

            userTexts = new UserTextsMemento(memento.GetTexts()).GetTexts();
        }
    }

    public class Memory
    {
        private readonly Stack<IMemento> history;
        private readonly UserTexts userTexts;

        public Memory(UserTexts userTexts)
        {
            this.userTexts = userTexts;
            history = new Stack<IMemento>();
        }

        public void Backup() => history.Push(userTexts.Save());

        public void Undo()
        {
            if (history.Count == 0)
            {
                Console.WriteLine("History is empty.");
                return;
            }

            userTexts.Restore(history.Pop());
        }
    }
}
