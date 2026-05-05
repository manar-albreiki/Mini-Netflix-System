using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace project01
{
    public partial class Form1 : Form
    {
        List<Movie> movies = new List<Movie>();
        User currentUser = new User("Mohammed");

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            Movie m = new Movie(txtTitle.Text, txtGenre.Text, int.Parse(txtRate.Text));

            movies.Add(m);
            listBox1.Items.Add(m.Title + " - Rating: " + m.Rate);

            MessageBox.Show("Movie Added!");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                Movie m = movies[listBox1.SelectedIndex];

                lblTitle.Text = "Title: " + m.Title;
                lblGenre.Text = "Genre: " + m.Genre;
                lblRating.Text = "Rating: " + m.Rate;
            }
        }

        private void btnWatch_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select a movie!");
                return;
            }

            Movie m = movies[listBox1.SelectedIndex];

            currentUser.WatchMovie(m);

            lblWatchCount.Text = "Watch Count: " + currentUser.WatchCount;

            MessageBox.Show(currentUser.Name + " is watching " + m.Title);
        }

        private void btnRate_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select a movie!");
                return;
            }

            int rate;

            if (int.TryParse(txtRate.Text, out rate))
            {
                if (rate >= 1 && rate <= 10)
                {
                    Movie m = movies[listBox1.SelectedIndex];

                    currentUser.RateMovie(m, rate);

                   
                    listBox1.Items[listBox1.SelectedIndex] =
                        m.Title + " - Rating: " + m.Rate;

                    MessageBox.Show("Rated successfully!");
                }
                else
                {
                    MessageBox.Show("Rate must be 1 to 10");
                }
            }
            else
            {
                MessageBox.Show("Enter valid number");
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            
        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void lblGenre_Click(object sender, EventArgs e)
        {
            
        }
        private void lblRating_Click(object sender, EventArgs e)
        {
            
        }

        private void txtGenre_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtRate_TextChanged(object sender, EventArgs e)
        {
            // not used
        }
    }

}