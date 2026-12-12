using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ArmenianLebaneseTranslator.Forms.Learning_Form_Categories;

namespace ArmenianLebaneseTranslator.Forms
{
    public partial class Learning_Form : Form
    {
        private const int LessonLength = 5;
        private static readonly Color[] Colors =
        {
            Color.IndianRed, Color.DarkOrange, Color.Gold, Color.SeaGreen,
            Color.RoyalBlue, Color.MediumPurple, Color.HotPink, Color.White, Color.Black
        };
        private readonly Random random = new Random();
        private ProfileStore store;
        private Profile profile;
        private Button[] answers;
        private string[][] deck;
        private string[] current;
        private readonly string[][] displayed = new string[6][];
        private int completed;
        private int selectedMatch = -1;
        private int matches;
        private bool ready;
        private bool waitingForNext;
        private bool FromArabic => direction.SelectedIndex == 1;
        private int Source => FromArabic ? 2 : 1;
        private int Target => FromArabic ? 1 : 2;

        public Learning_Form() { InitializeComponent(); }

        internal Learning_Form(ProfileStore store, Profile profile) : this()
        {
            this.store = store;
            this.profile = profile;
            answers = new[] { answer0, answer1, answer2, answer3, answer4, answer5 };
            ready = true;
            StartLesson();
        }

        private void CategoryChanged(object sender, EventArgs e)
        {
            if (!ready) return;
            if (activity.SelectedIndex == 3 && category.SelectedIndex != 0) activity.SelectedIndex = 0;
            else StartLesson();
        }

        private void ActivityChanged(object sender, EventArgs e)
        {
            if (!ready) return;
            if (activity.SelectedIndex == 3 && category.SelectedIndex != 0) category.SelectedIndex = 0;
            else StartLesson();
        }

        private void DirectionChanged(object sender, EventArgs e) { if (ready) StartLesson(); }
        private void RetryClick(object sender, EventArgs e) => StartLesson();

        private void StartLesson()
        {
            deck = Shuffle(Phrasebook.LessonEntries(category.Text));
            if (deck.Length == 0) return;
            switch (category.Text)
            {
                case "Days": illustration.Image = Properties.Resources.Days; break;
                case "Months": illustration.Image = Properties.Resources.Months; break;
                case "Seasons": illustration.Image = Properties.Resources.Four_Season; break;
                default: illustration.Image = Properties.Resources.Color_Category; break;
            }
            completed = 0;
            progress.Value = 0;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            feedback.Text = "";
            next.Enabled = false;
            checkAnswer.Enabled = typedAnswer.Enabled = false;
            swatch.BackColor = Color.White;
            swatch.BorderStyle = BorderStyle.None;
            waitingForNext = false;
            selectedMatch = -1;
            matches = 0;
            typedAnswer.Clear();
            foreach (Button answer in answers)
            {
                ResetAnswer(answer);
            }
            UpdateProgress();
            current = deck[completed % deck.Length];
            switch (activity.SelectedIndex)
            {
                case 1: ShowMatches(); break;
                case 2:
                    instructions.Text = "Think of the translation, then reveal it.";
                    SetPrompt(current[Source], FromArabic);
                    ShowAnswer(0, "Reveal", null, false);
                    break;
                case 3:
                    instructions.Text = FromArabic ? "Choose the Armenian color name." : "Choose the Lebanese Arabic color name.";
                    SetPrompt("Name this color", false);
                    swatch.BackColor = Colors[Array.IndexOf(Phrasebook.LessonEntries("Colors"), current)];
                    swatch.BorderStyle = BorderStyle.FixedSingle;
                    ShowOptions();
                    break;
                case 4:
                    instructions.Text = "Type the translation, then check your answer.";
                    SetPrompt(current[Source], FromArabic);
                    typedAnswer.RightToLeft = FromArabic ? RightToLeft.No : RightToLeft.Yes;
                    typedAnswer.Enabled = checkAnswer.Enabled = true;
                    break;
                default:
                    instructions.Text = "Choose the correct translation.";
                    SetPrompt(current[Source], FromArabic);
                    ShowOptions();
                    break;
            }
        }

        private string[][] Shuffle(System.Collections.Generic.IEnumerable<string[]> items)
        {
            return items.OrderBy(_ => random.Next()).ToArray();
        }

        private void SetPrompt(string text, bool arabic)
        {
            prompt.Text = text;
            prompt.RightToLeft = arabic ? RightToLeft.Yes : RightToLeft.No;
        }

        private void ShowOptions()
        {
            var index = Shuffle(Shuffle(deck.Where(entry => entry != current)).Take(3).Concat(new[] { current }));
            for (int i = 0; i < index.Length; i++)
                ShowAnswer(i, index[i][Target], index[i], !FromArabic);
        }

        private void ShowMatches()
        {
            instructions.Text = "Select an item on the left, then its match on the right.";
            SetPrompt("Match three pairs", false);
            var left = Shuffle(deck).Take(3).ToArray();
            var right = Shuffle(left);
            for (int i = 0; i < left.Length; i++)
            {
                ShowAnswer(i * 2, left[i][Source], left[i], FromArabic);
                ShowAnswer(i * 2 + 1, right[i][Target], right[i], !FromArabic);
            }
        }

        private void ShowAnswer(int index, string text, string[] value, bool arabic)
        {
            displayed[index] = value;
            var button = answers[index];
            button.Text = text;
            button.RightToLeft = arabic ? RightToLeft.Yes : RightToLeft.No;
            button.Enabled = true;
            button.BackColor = Color.FromArgb(240, 247, 252);
            button.FlatAppearance.BorderSize = 1;
        }

        private static void ResetAnswer(Button button)
        {
            button.Text = "";
            button.Enabled = false;
            button.BackColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
        }

        private void AnswerClick(object sender, EventArgs e)
        {
            if (!ready || waitingForNext) return;
            int index = int.Parse((string)((Button)sender).Tag);
            if (activity.SelectedIndex == 1)
            {
                Match(index);
                return;
            }

            if (activity.SelectedIndex == 2 && index == 0)
            {
                SetPrompt(current[Source] + "  •  " + current[Target], false);
                ResetAnswer(answer0);
                ShowAnswer(2, "I knew it", current, false);
                ShowAnswer(3, "Still learning", null, false);
                return;
            }

            if (activity.SelectedIndex != 2)
            {
                for (int i = 0; i < answers.Length; i++)
                {
                    if (answers[i].Enabled && displayed[i] == current)
                        answers[i].BackColor = Color.FromArgb(201, 225, 242);
                }
            }
            Score(displayed[index] == current, current[Target]);
            FinishQuestion();
        }

        private void Match(int index)
        {
            if (index % 2 == 0)
            {
                if (selectedMatch >= 0) answers[selectedMatch].BackColor = Color.FromArgb(240, 247, 252);
                selectedMatch = index;
                answers[index].BackColor = Color.FromArgb(201, 225, 242);
                feedback.Text = "Now choose its match on the right.";
                return;
            }

            if (selectedMatch < 0)
            {
                feedback.Text = "Choose an item on the left first.";
                return;
            }
            bool same = displayed[selectedMatch] == displayed[index];
            Score(same, same ? "" : null);
            if (!same) return;
            answers[selectedMatch].Enabled = answers[index].Enabled = false;
            selectedMatch = -1;
            if (++matches == 3) FinishQuestion();
        }

        private void CheckAnswerClick(object sender, EventArgs e)
        {
            if (!ready || waitingForNext) return;
            string guess = Phrasebook.Normalize(typedAnswer.Text);
            if (guess.Length == 0) { feedback.Text = "Type an answer first."; return; }
            Score(guess == Phrasebook.Normalize(current[Target]), current[Target]);
            FinishQuestion();
        }

        private void Score(bool correct, string expected)
        {
            profile.Attempts++;
            if (correct) { profile.Correct++; profile.Points += 10; }
            feedback.Text = correct ? "Correct! +10 XP"
                : expected == null ? "Those do not match. Try another pair." : "Answer: " + expected;
            UpdateProgress();
            store.SaveWithFeedback(feedback);
        }

        private void FinishQuestion()
        {
            waitingForNext = true;
            foreach (Button answer in answers) answer.Enabled = false;
            typedAnswer.Enabled = checkAnswer.Enabled = false;
            completed++;
            progress.Value = completed;
            if (completed < LessonLength)
            {
                UpdateProgress();
                next.Enabled = true;
                return;
            }

            profile.CompletedLessons++;
            UpdateProgress();
            feedback.Text = "Lesson complete. " + feedback.Text;
            store.SaveWithFeedback(feedback);
        }

        private void NextClick(object sender, EventArgs e)
        {
            if (completed < LessonLength) ShowQuestion();
        }

        private void UpdateProgress()
        {
            points.Text = $"{profile.Points} XP   ·   {profile.Correct} correct   ·   {profile.CompletedLessons} lessons completed   ·   {completed}/{LessonLength} this lesson";
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (var form = new Color_Form()) FormNavigation.Open(this, form);
        }

        private void btnDay_Month_Season_Click(object sender, EventArgs e)
        {
            using (var form = new Day_Months_Season_Form(category.Text)) FormNavigation.Open(this, form);
        }

        private void btnBack_Click(object sender, EventArgs e) => Close();
    }
}
