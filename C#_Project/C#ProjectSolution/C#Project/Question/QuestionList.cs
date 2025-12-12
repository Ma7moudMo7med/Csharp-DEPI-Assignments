using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Project.Complete
{
    internal class QuestionList<T> : List<T> where T : Question, ICloneable

    {
        private readonly string? LogFilePath;

        public QuestionList(string _LogFilePath)
        { 
            LogFilePath = _LogFilePath ?? throw new ArgumentNullException(nameof(LogFilePath));
            EnsureLogDirectory();
        }
        private void EnsureLogDirectory()
        {
            var dir = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
        public QuestionList() : base() { }

        public new void Add(T question)
        {
            base.Add(question);
            LogQuestion(question);
        }

        public new void AddRange(IEnumerable<T> questions)
        {
            base.AddRange(questions);
            foreach (var q in questions)
                LogQuestion(q);
        }

        public object Clone()
        {
            var clonedList = new QuestionList<T>(this.LogFilePath);
            foreach (var q in this)
                clonedList.Add((T)q.Clone());
            return clonedList;
        }

        private void LogQuestion(Question question)
        {
            if (string.IsNullOrEmpty(LogFilePath)) return;
            using (StreamWriter writer = new StreamWriter(LogFilePath, true))
            { writer.WriteLine(question.ToString()); }

        }

        public string ReadLog(string _LogFilePath) =>
            File.Exists(_LogFilePath) ? File.ReadAllText(_LogFilePath) : string.Empty;
    }
}
