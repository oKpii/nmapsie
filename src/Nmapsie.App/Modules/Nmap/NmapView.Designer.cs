using System.ComponentModel;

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
    private TextBox target;
    private Label lblProfile;
    private ComboBox profile;
    private Button run;
    private Button stop;
    private Label lblOptions;
    private TextBox options;
    private Button export;
    private Button clear;
    private TabControl tabs;
    private TabPage tabResults;
    private DataGridView results;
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
    /// :)
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        bar = new TableLayoutPanel();
        lblTarget = new Label();
        target = new TextBox();
        lblProfile = new Label();
        profile = new ComboBox();
        run = new Button();
        stop = new Button();
        lblOptions = new Label();
        options = new TextBox();
        export = new Button();
        clear = new Button();
        tabs = new TabControl();
        tabResults = new TabPage();
        results = new DataGridView();
        colAddress = new DataGridViewTextBoxColumn();
        colHostname = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colPort = new DataGridViewTextBoxColumn();
        colProtocol = new DataGridViewTextBoxColumn();
        colPortState = new DataGridViewTextBoxColumn();
        colService = new DataGridViewTextBoxColumn();
        colVersion = new DataGridViewTextBoxColumn();
        tabRaw = new TabPage();
        raw = new TextBox();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        bar.SuspendLayout();
        tabs.SuspendLayout();
        tabResults.SuspendLayout();
        ((ISupportInitialize)results).BeginInit();  // vue avec ClaudeAI, empêche que la modification du DataGridView ne déclenche une action.
        tabRaw.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // bar
        // 
        bar.ColumnCount = 6;
        bar.ColumnStyles.Add(new ColumnStyle());
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bar.ColumnStyles.Add(new ColumnStyle());
        bar.ColumnStyles.Add(new ColumnStyle());
        bar.ColumnStyles.Add(new ColumnStyle());
        bar.ColumnStyles.Add(new ColumnStyle());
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
        bar.Dock = DockStyle.Top;
        bar.Location = new Point(0, 0);
        bar.Name = "bar";
        bar.RowCount = 2;
        bar.RowStyles.Add(new RowStyle());
        bar.RowStyles.Add(new RowStyle());
        bar.Size = new Size(900, 88);
        bar.TabIndex = 0;
        // 
        // lblTarget
        // 
        lblTarget.AutoSize = true;
        lblTarget.Location = new Point(3, 0);
        lblTarget.Name = "lblTarget";
        lblTarget.Size = new Size(59, 20);
        lblTarget.TabIndex = 0;
        lblTarget.Text = "Cible(s)";
        // 
        // target
        // 
        target.Dock = DockStyle.Fill;
        target.Location = new Point(70, 3);
        target.Name = "target";
        target.Size = new Size(319, 27);
        target.TabIndex = 1;
        // 
        // lblProfile
        // 
        lblProfile.AutoSize = true;
        lblProfile.Location = new Point(395, 0);
        lblProfile.Name = "lblProfile";
        lblProfile.Size = new Size(44, 20);
        lblProfile.TabIndex = 2;
        lblProfile.Text = "Profil";
        // 
        // profile
        // 
        profile.DropDownStyle = ComboBoxStyle.DropDownList;
        profile.Location = new Point(445, 3);
        profile.Name = "profile";
        profile.Size = new Size(260, 28);
        profile.TabIndex = 3;
        // 
        // run
        // 
        run.AutoSize = true;
        run.Location = new Point(711, 3);
        run.Name = "run";
        run.Size = new Size(105, 30);
        run.TabIndex = 4;
        run.Text = "Exécuter";
        // 
        // stop
        // 
        stop.AutoSize = true;
        stop.Enabled = false;
        stop.Location = new Point(822, 3);
        stop.Name = "stop";
        stop.Size = new Size(75, 30);
        stop.TabIndex = 5;
        stop.Text = "Arrêter";
        // 
        // lblOptions
        // 
        lblOptions.AutoSize = true;
        lblOptions.Location = new Point(3, 36);
        lblOptions.Name = "lblOptions";
        lblOptions.Size = new Size(61, 20);
        lblOptions.TabIndex = 6;
        lblOptions.Text = "Options";
        // 
        // options
        // 
        bar.SetColumnSpan(options, 3);
        options.Dock = DockStyle.Fill;
        options.Location = new Point(70, 39);
        options.Name = "options";
        options.Size = new Size(635, 27);
        options.TabIndex = 7;
        // 
        // export
        // 
        export.AutoSize = true;
        export.Enabled = false;
        export.Location = new Point(711, 39);
        export.Name = "export";
        export.Size = new Size(105, 30);
        export.TabIndex = 8;
        export.Text = "Exporter CSV";
        // 
        // clear
        // 
        clear.AutoSize = true;
        clear.Location = new Point(822, 39);
        clear.Name = "clear";
        clear.Size = new Size(75, 30);
        clear.TabIndex = 9;
        clear.Text = "Effacer";
        // 
        // tabs
        // 
        tabs.Controls.Add(tabResults);
        tabs.Controls.Add(tabRaw);
        tabs.Dock = DockStyle.Fill;
        tabs.Location = new Point(0, 88);
        tabs.Name = "tabs";
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(900, 486);
        tabs.TabIndex = 1;
        // 
        // tabResults
        // 
        tabResults.Controls.Add(results);
        tabResults.Location = new Point(4, 29);
        tabResults.Name = "tabResults";
        tabResults.Size = new Size(892, 453);
        tabResults.TabIndex = 0;
        tabResults.Text = "Résultats";
        // 
        // results
        // 
        results.AllowUserToAddRows = false;
        results.AllowUserToDeleteRows = false;
        results.ColumnHeadersHeight = 29;
        results.Dock = DockStyle.Fill;
        results.Location = new Point(0, 0);
        results.Name = "results";
        results.ReadOnly = true;
        results.RowHeadersWidth = 51;
        results.Size = new Size(892, 453);
        results.TabIndex = 0;
        results.Columns.AddRange(new DataGridViewColumn[] 
            { colAddress, 
                colHostname, 
                colStatus, 
                colPort, 
                colProtocol, 
                colPortState, 
                colService, 
                colVersion }
        );
        //
        // colXYZ
        //
        colAddress.HeaderText = "Address";
        colAddress.Name = "colAddress";
        colHostname.HeaderText = "Hostname";
        colHostname.Name = "colHostname";
        colStatus.HeaderText = "Status";
        colStatus.Name = "colStatus";
        colPort.HeaderText = "Port";
        colPort.Name = "colPort";
        colProtocol.HeaderText = "Protocol";
        colProtocol.Name = "colProtocol";
        colPortState.HeaderText = "State";
        colPortState.Name = "colPortState";
        colService.HeaderText = "Service";
        colService.Name = "colService";
        colVersion.HeaderText = "Version";
        colVersion.Name = "colVersion";
        // 
        // tabRaw
        // 
        tabRaw.Controls.Add(raw);
        tabRaw.Location = new Point(4, 29);
        tabRaw.Name = "tabRaw";
        tabRaw.Size = new Size(892, 453);
        tabRaw.TabIndex = 1;
        tabRaw.Text = "Sortie brute";
        // 
        // raw
        // 
        raw.Dock = DockStyle.Fill;
        raw.Location = new Point(0, 0);
        raw.Multiline = true;
        raw.Name = "raw";
        raw.ReadOnly = true;
        raw.ScrollBars = ScrollBars.Both;
        raw.Size = new Size(892, 453);
        raw.TabIndex = 0;
        // 
        // statusStrip
        // 
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 574);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(900, 26);
        statusStrip.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(35, 20);
        statusLabel.Text = "Prêt";
        // 
        // NmapView
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(tabs);
        Controls.Add(statusStrip);
        Controls.Add(bar);
        Margin = new Padding(3, 4, 3, 4);
        Size = new Size(900, 600);
        bar.ResumeLayout(false);
        bar.PerformLayout();
        tabs.ResumeLayout(false);
        tabResults.ResumeLayout(false);
        ((ISupportInitialize)results).EndInit();
        tabRaw.ResumeLayout(false);
        tabRaw.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
    
    #endregion
}