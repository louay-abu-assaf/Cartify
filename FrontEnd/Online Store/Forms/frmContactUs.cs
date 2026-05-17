using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Store.Forms
{
    public partial class frmContactUs : Form
    {
        public frmContactUs()
        {
            InitializeComponent();
        }

        private void frmContactUs_Load(object sender, EventArgs e)
        {
            lblContactUs.Text = @"As an Information Technology Engineer, I specialize in architecting 
scalable solutions and transforming complex logic into seamless 
digital experiences.

My passion lies in bridging the gap between robust technical 
requirements and intuitive user-centric design. 

Let’s innovate together—reach out to me on LinkedIn.";
        }

        private void siticoneCloseButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            string url = "https://www.linkedin.com/in/louay-abu-assaf-dev";

            try
            {
                // هذه الطريقة تفتح الرابط بالمتصفح الافتراضي للجهاز (وهو الأفضل برمجياً)
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // ضرورية جداً في إصدارات .NET الحديثة
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open the link: " + ex.Message);
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            string url = "https://github.com/louay-abu-assaf";

            try
            {
                // هذه الطريقة تفتح الرابط بالمتصفح الافتراضي للجهاز (وهو الأفضل برمجياً)
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // ضرورية جداً في إصدارات .NET الحديثة
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open the link: " + ex.Message);
            }
        }
    }
}
