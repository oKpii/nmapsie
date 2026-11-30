using System.ComponentModel;
using Nmapsie.Core.Models;

namespace Nmapsie.App.Modules.Nmap;

partial class NmapView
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

    private TableLayoutPanel bar;
    private Label lblTarget;
    private System.Windows.Forms.TextBox target;
    private Label lblProfile;
    private ComboBox profile;
    private System.Windows.Forms.Button run;
    private Button stop;
    private Label lblOptions;
    private System.Windows.Forms.TextBox options;
    private Button export;
    private Button clear;
    private TabControl tabs;
    private TabPage tabResults;
    private System.Windows.Forms.DataGridView results;
    private DataGridViewTextBoxColumn colAddress;
    private DataGridViewTextBoxColumn colHostname;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colPort;
    private DataGridViewTextBoxColumn colProtocol;
    private DataGridViewTextBoxColumn colPortState;
    private DataGridViewTextBoxColumn colService;
    private DataGridViewTextBoxColumn colVersion;
    private TabPage tabRaw;
    private TextBox raw;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;

    
    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        bar = new System.Windows.Forms.TableLayoutPanel();
        target = new System.Windows.Forms.TextBox();
        lblProfile = new System.Windows.Forms.Label();
        profile = new System.Windows.Forms.ComboBox();
        run = new System.Windows.Forms.Button();
        stop = new System.Windows.Forms.Button();
        lblOptions = new System.Windows.Forms.Label();
        options = new System.Windows.Forms.TextBox();
        export = new System.Windows.Forms.Button();
        clear = new System.Windows.Forms.Button();
        lblTarget = new System.Windows.Forms.Label();
        tabs = new System.Windows.Forms.TabControl();
        tabResults = new System.Windows.Forms.TabPage();
        results = new System.Windows.Forms.DataGridView();
        colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colHostname = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPort = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colProtocol = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPortState = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colService = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colVersion = new System.Windows.Forms.DataGridViewTextBoxColumn();
        tabRaw = new System.Windows.Forms.TabPage();
        raw = new System.Windows.Forms.TextBox();
        statusStrip = new System.Windows.Forms.StatusStrip();
        statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
        bar.SuspendLayout();
        tabs.SuspendLayout();
        tabResults.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)results).BeginInit();
        tabRaw.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // bar
        // 
        bar.ColumnCount = 6;
        bar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        bar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        bar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        bar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        bar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        bar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        bar.Controls.Add(target, 1, 0);
        bar.Controls.Add(lblProfile, 2, 0);
        bar.Controls.Add(profile, 3, 0);
        bar.Controls.Add(run, 4, 0);
        bar.Controls.Add(stop, 5, 0);
        bar.Controls.Add(lblOptions, 0, 1);
        bar.Controls.Add(options, 1, 1);
        bar.Controls.Add(export, 4, 1);
        bar.Controls.Add(clear, 5, 1);
        bar.Controls.Add(lblTarget, 0, 0);
        bar.Dock = System.Windows.Forms.DockStyle.Top;
        bar.Location = new System.Drawing.Point(0, 0);
        bar.Name = "bar";
        bar.RowCount = 2;
        bar.RowStyles.Add(new System.Windows.Forms.RowStyle());
        bar.RowStyles.Add(new System.Windows.Forms.RowStyle());
        bar.Size = new System.Drawing.Size(900, 88);
        bar.TabIndex = 0;
        // 
        // target
        // 
        target.Dock = System.Windows.Forms.DockStyle.Fill;
        target.Location = new System.Drawing.Point(70, 3);
        target.Name = "target";
        target.Size = new System.Drawing.Size(319, 27);
        target.TabIndex = 1;
        // 
        // lblProfile
        // 
        lblProfile.AutoSize = true;
        lblProfile.Location = new System.Drawing.Point(395, 0);
        lblProfile.Name = "lblProfile";
        lblProfile.Size = new System.Drawing.Size(44, 20);
        lblProfile.TabIndex = 2;
        lblProfile.Text = "Profil";
        // 
        // profile
        // 
        profile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        profile.Location = new System.Drawing.Point(445, 3);
        profile.Name = "profile";
        profile.Size = new System.Drawing.Size(260, 28);
        profile.DataSource = Enum.GetValues<ScanType>();
        profile.TabIndex = 3;
        //profile.SelectedIndex = 0;
        // 
        // run
        // 
        run.AutoSize = true;
        run.Location = new System.Drawing.Point(711, 3);
        run.Name = "run";
        run.Size = new System.Drawing.Size(105, 30);
        run.TabIndex = 4;
        run.Text = "Exécuter";
        run.Click += run_Click;
        // 
        // stop
        // 
        stop.AutoSize = true;
        stop.Enabled = false;
        stop.Location = new System.Drawing.Point(822, 3);
        stop.Name = "stop";
        stop.Size = new System.Drawing.Size(75, 30);
        stop.TabIndex = 5;
        stop.Text = "Arrêter";
        stop.Click += stop_Click;
        // 
        // lblOptions
        // 
        lblOptions.AutoSize = true;
        lblOptions.Location = new System.Drawing.Point(3, 36);
        lblOptions.Name = "lblOptions";
        lblOptions.Size = new System.Drawing.Size(61, 20);
        lblOptions.TabIndex = 6;
        lblOptions.Text = "Options";
        // 
        // options
        // 
        bar.SetColumnSpan(options, 3);
        options.Dock = System.Windows.Forms.DockStyle.Fill;
        options.Location = new System.Drawing.Point(70, 39);
        options.Name = "options";
        options.Size = new System.Drawing.Size(635, 27);
        options.TabIndex = 7;
        // 
        // export
        // 
        export.AutoSize = true;
        export.Enabled = false;
        export.Location = new System.Drawing.Point(711, 39);
        export.Name = "export";
        export.Size = new System.Drawing.Size(105, 30);
        export.TabIndex = 8;
        export.Text = "Exporter CSV";
        // 
        // clear
        // 
        clear.AutoSize = true;
        clear.Location = new System.Drawing.Point(822, 39);
        clear.Name = "clear";
        clear.Size = new System.Drawing.Size(75, 30);
        clear.TabIndex = 9;
        clear.Text = "Effacer";
        clear.Click += clear_Click;
        // 
        // lblTarget
        // 
        lblTarget.AutoSize = true;
        lblTarget.Location = new System.Drawing.Point(3, 0);
        lblTarget.Name = "lblTarget";
        lblTarget.Size = new System.Drawing.Size(59, 20);
        lblTarget.TabIndex = 0;
        lblTarget.Text = "Cible(s)";
        // 
        // tabs
        // 
        tabs.Controls.Add(tabResults);
        tabs.Controls.Add(tabRaw);
        tabs.Dock = System.Windows.Forms.DockStyle.Fill;
        tabs.Location = new System.Drawing.Point(0, 88);
        tabs.Name = "tabs";
        tabs.SelectedIndex = 0;
        tabs.Size = new System.Drawing.Size(900, 486);
        tabs.TabIndex = 1;
        // 
        // tabResults
        // 
        tabResults.Controls.Add(results);
        tabResults.Location = new System.Drawing.Point(4, 29);
        tabResults.Name = "tabResults";
        tabResults.Size = new System.Drawing.Size(892, 453);
        tabResults.TabIndex = 0;
        tabResults.Text = "Résultats";
        // 
        // results
        // 
        results.AllowUserToAddRows = false;
        results.AllowUserToDeleteRows = false;
        results.ColumnHeadersHeight = 29;
        //results.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colAddress, colHostname, colStatus, colPort, colProtocol, colPortState, colService, colVersion });
        results.Dock = System.Windows.Forms.DockStyle.Fill;
        results.Location = new System.Drawing.Point(0, 0);
        results.Name = "results";
        results.ReadOnly = true;
        results.RowHeadersWidth = 51;
        results.Size = new System.Drawing.Size(892, 453);
        results.TabIndex = 0;
        // 
        // colAddress
        // 
        /*colAddress.HeaderText = "Address";
        colAddress.MinimumWidth = 6;
        colAddress.Name = "colAddress";
        colAddress.ReadOnly = true;
        colAddress.Width = 125;
        // 
        // colHostname
        // 
        colHostname.HeaderText = "Hostname";
        colHostname.MinimumWidth = 6;
        colHostname.Name = "colHostname";
        colHostname.ReadOnly = true;
        colHostname.Width = 125;
        // 
        // colStatus
        // 
        colStatus.HeaderText = "Status";
        colStatus.MinimumWidth = 6;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.Width = 125;
        // 
        // colPort
        // 
        colPort.HeaderText = "Port";
        colPort.MinimumWidth = 6;
        colPort.Name = "colPort";
        colPort.ReadOnly = true;
        colPort.Width = 125;
        // 
        // colProtocol
        // 
        colProtocol.HeaderText = "Protocol";
        colProtocol.MinimumWidth = 6;
        colProtocol.Name = "colProtocol";
        colProtocol.ReadOnly = true;
        colProtocol.Width = 125;
        // 
        // colPortState
        // 
        colPortState.HeaderText = "State";
        colPortState.MinimumWidth = 6;
        colPortState.Name = "colPortState";
        colPortState.ReadOnly = true;
        colPortState.Width = 125;
        // 
        // colService
        // 
        colService.HeaderText = "Service";
        colService.MinimumWidth = 6;
        colService.Name = "colService";
        colService.ReadOnly = true;
        colService.Width = 125;
        // 
        // colVersion
        // 
        colVersion.HeaderText = "Version";
        colVersion.MinimumWidth = 6;
        colVersion.Name = "colVersion";
        colVersion.ReadOnly = true;
        colVersion.Width = 125;*/
        // 
        // tabRaw
        // 
        tabRaw.Controls.Add(raw);
        tabRaw.Location = new System.Drawing.Point(4, 29);
        tabRaw.Name = "tabRaw";
        tabRaw.Size = new System.Drawing.Size(892, 453);
        tabRaw.TabIndex = 1;
        tabRaw.Text = "Sortie brute";
        // 
        // raw
        // 
        raw.Dock = System.Windows.Forms.DockStyle.Fill;
        raw.Location = new System.Drawing.Point(0, 0);
        raw.Multiline = true;
        raw.Name = "raw";
        raw.ReadOnly = true;
        raw.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        raw.Size = new System.Drawing.Size(892, 453);
        raw.TabIndex = 0;
        // 
        // statusStrip
        // 
        statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
        statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { statusLabel });
        statusStrip.Location = new System.Drawing.Point(0, 574);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new System.Drawing.Size(900, 26);
        statusStrip.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new System.Drawing.Size(35, 20);
        statusLabel.Text = "Prêt";
        // 
        // NmapView
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        Controls.Add(tabs);
        Controls.Add(statusStrip);
        Controls.Add(bar);
        Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
        Size = new System.Drawing.Size(900, 600);
        bar.ResumeLayout(false);
        bar.PerformLayout();
        tabs.ResumeLayout(false);
        tabResults.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)results).EndInit();
        tabRaw.ResumeLayout(false);
        tabRaw.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
    
    #endregion
}