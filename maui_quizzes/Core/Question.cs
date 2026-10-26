using System;
using System.Collections.Generic;
using System.Text;

namespace maui_quizzes.Core
{
    public class Question
    {
        public string Content { get; set; }
        public string[] Answers { get; set; }
        public int CorrectAnswerIndex { get; set; }

        public Question(string content, string[] answers, int correctAnswerIndex)
        {
            Content = content;
            Answers = answers;
            CorrectAnswerIndex = correctAnswerIndex;
        }
    }
}
