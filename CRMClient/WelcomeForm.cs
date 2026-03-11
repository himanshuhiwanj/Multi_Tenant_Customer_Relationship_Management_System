namespace CRMClient;

public partial class WelcomeForm : Form
{
    private int currentSlide = 0;
    private readonly string[] titles = {
        "Secure Multi-Tenancy",
        "Customer Management",
        "Business Insights"
    };
    private readonly string[] descriptions = {
        "Experience complete data isolation for your business. Each tenant's data is safely segregated and private.",
        "Manage your customers with ease. Track details, contact info, and history in one professional dashboard.",
        "Gain actionable insights into your business performance with our advanced data tracking and analysis tools."
    };
    private readonly string[] images = {
        "slide1.png",
        "slide2.png",
        "slide3.png"
    };

    public WelcomeForm()
    {
        InitializeComponent();
        UpdateSlide();
    }

    private void UpdateSlide()
    {
        lblTitle.Text = titles[currentSlide];
        lblDescription.Text = descriptions[currentSlide];
        string imagePath = System.IO.Path.Combine(Application.StartupPath, "Resources", images[currentSlide]);
        if (System.IO.File.Exists(imagePath))
        {
            picSlide.Image = System.Drawing.Image.FromFile(imagePath);
        }

        btnBack.Enabled = currentSlide > 0;
        btnNext.Text = currentSlide == titles.Length - 1 ? "Get Started" : "Next →";
        
        // Update dots (simple visual indicator)
        lblDots.Text = string.Join(" ", Enumerable.Range(0, titles.Length).Select(i => i == currentSlide ? "●" : "○"));
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        if (currentSlide < titles.Length - 1)
        {
            currentSlide++;
            UpdateSlide();
        }
        else
        {
            // Transition to Login
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        if (currentSlide > 0)
        {
            currentSlide--;
            UpdateSlide();
        }
    }
}
