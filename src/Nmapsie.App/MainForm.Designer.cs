using System.ComponentModel;
using Nmapsie.App.Modules.Nmap;

namespace Nmapsie.App;

partial class MainForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }
    
    private NmapView nmapView;

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// Hihi j'ai modifié :)
    /// the contents of this method with the code editor. 
    /// </summary>
    private void InitializeComponent()
    {
        nmapView = new Nmapsie.App.Modules.Nmap.NmapView();
        SuspendLayout();
        // 
        // nmapView
        // 
        nmapView.Dock = DockStyle.Fill;
        nmapView.Location = new Point(0, 0);
        nmapView.Margin = new Padding(3, 4, 3, 4);
        nmapView.Name = "nmapView";
        nmapView.Size = new Size(1257, 933);
        nmapView.TabIndex = 0;
        //nmapView.Load += nmapView_Load;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1257, 933);
        Controls.Add(nmapView);
        Margin = new Padding(3, 4, 3, 4);
        Text = "Nmapsie";
        ResumeLayout(false);
    }

    #endregion
}