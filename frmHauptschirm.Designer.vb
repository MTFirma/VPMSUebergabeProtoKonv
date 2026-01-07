<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHauptmenu
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

    'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
    'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
    'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnStart = New System.Windows.Forms.Button()
        Me.btnBeenden = New System.Windows.Forms.Button()
        Me.lblBeschreibung = New System.Windows.Forms.Label()
        Me.lblSoftwareversion = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnStart
        '
        Me.btnStart.Location = New System.Drawing.Point(31, 132)
        Me.btnStart.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(225, 35)
        Me.btnStart.TabIndex = 0
        Me.btnStart.Text = "Start"
        Me.btnStart.UseVisualStyleBackColor = True
        '
        'btnBeenden
        '
        Me.btnBeenden.Location = New System.Drawing.Point(390, 132)
        Me.btnBeenden.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnBeenden.Name = "btnBeenden"
        Me.btnBeenden.Size = New System.Drawing.Size(225, 35)
        Me.btnBeenden.TabIndex = 1
        Me.btnBeenden.Text = "Beenden"
        Me.btnBeenden.UseVisualStyleBackColor = True
        '
        'lblBeschreibung
        '
        Me.lblBeschreibung.AutoSize = True
        Me.lblBeschreibung.Location = New System.Drawing.Point(26, 91)
        Me.lblBeschreibung.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblBeschreibung.Name = "lblBeschreibung"
        Me.lblBeschreibung.Size = New System.Drawing.Size(589, 20)
        Me.lblBeschreibung.TabIndex = 2
        Me.lblBeschreibung.Text = "Mit diesem Programm wird das Übergabeprotokoll in die definierte Form konvertiert" &
    ""
        '
        'lblSoftwareversion
        '
        Me.lblSoftwareversion.AutoSize = True
        Me.lblSoftwareversion.Location = New System.Drawing.Point(12, 9)
        Me.lblSoftwareversion.Name = "lblSoftwareversion"
        Me.lblSoftwareversion.Size = New System.Drawing.Size(139, 20)
        Me.lblSoftwareversion.TabIndex = 3
        Me.lblSoftwareversion.Text = "Softwareveversion"
        '
        'frmHauptmenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(658, 198)
        Me.Controls.Add(Me.lblSoftwareversion)
        Me.Controls.Add(Me.lblBeschreibung)
        Me.Controls.Add(Me.btnBeenden)
        Me.Controls.Add(Me.btnStart)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmHauptmenu"
        Me.Text = "VPMS-Übergabeprotokoll konvertieren"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnStart As Button
    Friend WithEvents btnBeenden As Button
    Friend WithEvents lblBeschreibung As Label
    Friend WithEvents lblSoftwareversion As Label
End Class
