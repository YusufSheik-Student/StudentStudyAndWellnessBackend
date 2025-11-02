using StudentStudyAndWellness.Helpers;
using StudentStudyAndWellness.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace StudentStudyAndWellnessApp
{
    public partial class MainWindow : Window
    {
        private readonly ApiClient _api;

        public MainWindow()
        {
            InitializeComponent();
            _api = new ApiClient("https://localhost:5001/"); // replace with your API URL
        }

        private async void BtnFetchTasks_Click(object sender, RoutedEventArgs e)
        {
            lstResults.Items.Clear();
            var tasks = await _api.GetAsync<TaskModel[]>("api/tasks");
            if (tasks != null && tasks.Any())
            {
                foreach (var t in tasks)
                    lstResults.Items.Add($"{t.Id}: {t.Title} | Due: {t.DueDate}");
            }
            else lstResults.Items.Add("No tasks found.");
        }

        private async void BtnFetchNotes_Click(object sender, RoutedEventArgs e)
        {
            lstResults.Items.Clear();
            var notes = await _api.GetAsync<NoteModel[]>("api/notes");
            if (notes != null && notes.Any())
            {
                foreach (var n in notes)
                    lstResults.Items.Add($"{n.Id}: {n.Title} | Created: {n.CreatedAt}");
            }
            else lstResults.Items.Add("No notes found.");
        }

        private async void BtnFetchJournals_Click(object sender, RoutedEventArgs e)
        {
            lstResults.Items.Clear();
            var journals = await _api.GetAsync<JournalModel[]>("api/journals");
            if (journals != null && journals.Any())
            {
                foreach (var j in journals)
                    lstResults.Items.Add($"{j.Id}: {j.Entry} | Date: {j.Date}");
            }
            else lstResults.Items.Add("No journals found.");
        }

        private async void BtnFetchAISummaries_Click(object sender, RoutedEventArgs e)
        {
            lstResults.Items.Clear();
            var summaries = await _api.GetAsync<AISummaryModel[]>("api/aisummaries");
            if (summaries != null && summaries.Any())
            {
                foreach (var s in summaries)
                    lstResults.Items.Add($"{s.Id}: {s.Summary} | Created: {s.CreatedAt}");
            }
            else lstResults.Items.Add("No AI summaries found.");
        }
    }
}
