using System;
using System.Collections.Generic;
using System.Text;

namespace maui_quizzes.Core
{
    public class Quiz
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int Openings { get; set; }
        public DateTime CreatedAt { get; set; }
        public Question[] Questions { get; set; }

        public Quiz(string name, string code, int openings, DateTime createdAt, Question[] questions) {
            Name = name;
            Code = code;
            Openings = openings;
            CreatedAt = createdAt;
            Questions = questions;
        }
    }
}
