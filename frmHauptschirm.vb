Public Class frmHauptmenu

    Private Sub frmHauptmenu_Load(sender As Object, e As EventArgs) Handles Me.Load
        ' ******************************************
        ' Ermittlung und Anzeige der Softwareversion
        ' ******************************************

        'Dim ownVersion As New Version(Application.ProductVersion)
        'Dim exeVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version

        'lblSoftwareversion.Text = "Softwareversion: V" &
        'My.Application.Info.Version.Major.ToString & "." &
        'My.Application.Info.Version.Minor.ToString & "." &
        'My.Application.Info.Version.Build.ToString & "." &
        'My.Application.Info.Version.Revision.ToString

        lblSoftwareversion.Text = "Softwareversion: " & "V 1.1.0.0"   ' Veröffentlichen ist bei UNIQA nicht möglich

    End Sub
    Private Sub btnBeenden_Click(sender As Object, e As EventArgs) Handles btnBeenden.Click
        ' ****************
        ' Programm beenden
        ' ****************

        Me.Close()
    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        ' *******************************
        ' Konvertierung wird durchgeführt
        ' *******************************

        Dim dlgInputwahl As New OpenFileDialog

        Dim outline As New ArrayList

        Dim vorhanden As Boolean
        Dim inbeschreibung As Boolean
        Dim insubmodell As Boolean

        Dim antwort As Integer
        Dim ff As Integer
        Dim geslen As Integer
        Dim pos As Integer
        Dim i As Integer
        Dim gefunden As Integer
        Dim submodellanz As Integer
        Dim submodellmaxanz As Integer
        Dim beschreibunganz As Integer
        Dim beschreibungmaxanz As Integer

        Dim path As String
        Dim zwtext As String
        Dim outfile As String
        Dim infile As String
        Dim inzeile As String
        Dim zwdatum As String
        Dim fileauswahl As String
        Dim sparte As String            'hier steht die Sparte in Langtext
        Dim hauptmodell As String
        Dim pchauptmodell As String
        Dim submodell(250) As String
        Dim pcsubmodell(250) As String
        Dim gueltig_ab As String
        Dim vpms_version As String
        Dim beschreibung(12) As String
        Dim datum As String
        Dim suchsparte As String
        Dim suchhauptmodell As String
        Dim suchsubmodell As String
        Dim suchgueltig_ab As String
        Dim suchvpms_version As String
        Dim suchbeschreibung As String

        ' ============================================
        ' Auswahl des zu konvertierenden Übergabefiles
        ' ============================================
        dlgInputwahl.Title = "Auswahl des zu konvertierenden Übergabeprotokolls"
        dlgInputwahl.CheckFileExists = True
        dlgInputwahl.CheckPathExists = True
        dlgInputwahl.Filter = "Textfile (*.txt)|*.txt"
        dlgInputwahl.AddExtension = False
        dlgInputwahl.FilterIndex = 1
        dlgInputwahl.Multiselect = False
        dlgInputwahl.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        dlgInputwahl.InitialDirectory = "C:\Temp\VPMS_testen\KFZV398"

        If dlgInputwahl.ShowDialog = DialogResult.OK Then
            fileauswahl = dlgInputwahl.FileName
        Else
            MsgBox("Verarbeitung wurde abgebrochen", MsgBoxStyle.Information, "Hinweis")
            Exit Sub
        End If

        ' ==================================================
        ' Suchwerte und Verarbeitungsschalter initialisieren
        ' ==================================================
        suchsparte = "SPARTE:"
        suchhauptmodell = "HAUPTMODELL"
        suchsubmodell = "SUBMODELL"
        suchgueltig_ab = "GUELTIG_AB:"
        'suchvpms_version = "VPMS_VERSION:"
        suchvpms_version = "VERSIONSLAUFNUMMER:"
        suchbeschreibung = "BESCHREIBUNG"
        inbeschreibung = False
        insubmodell = False
        submodellanz = 0
        submodellmaxanz = 250
        beschreibunganz = 0
        beschreibungmaxanz = 12

        ' ================================================
        ' Ausgewähltes File in interner Variable speichern
        ' ================================================
        infile = fileauswahl

        ' =================================
        ' Check, ob File noch vorhanden ist
        ' =================================
        vorhanden = My.Computer.FileSystem.FileExists(infile)
        If vorhanden = False Then
            MsgBox("File " & infile & " ist nicht vorhanden!", MsgBoxStyle.Exclamation, "Verarbeitungsfehler")
            Exit Sub
        End If

        ' ==================================
        ' Ermittlung des Paths vom Inpitfile
        ' ==================================
        path = System.IO.Path.GetDirectoryName(infile)

        ' ============================================================
        ' Initalisierungen der gesuchten Werte - für Check ob gefunden
        ' ============================================================
        sparte = "X"
        hauptmodell = "X"
        vpms_version = "X"
        gueltig_ab = "X"

        ' ===============================================================
        ' Gewähltes Übergabeprotokoll öffnen und Satz für Satz durchlesen
        ' ===============================================================
        ff = FreeFile()
        FileOpen(ff, infile, OpenMode.Input, OpenAccess.Read, OpenShare.Shared)
        Do While Not EOF(ff)
            inzeile = LineInput(ff)

            inzeile = inzeile.ToUpper
            geslen = inzeile.Length

            If geslen <= 1 Then GoTo Weiterlesen

            If inzeile.Substring(0, 1) <> " " Then insubmodell = False

            ' ================
            ' SPARTE ermitteln
            ' ================
            gefunden = inzeile.IndexOf(suchsparte)
            If gefunden >= 0 Then
                pos = inzeile.IndexOf(":")
                If pos < 0 Then
                    MsgBox("Kein Doppelpunkt nach " & suchsparte & " gefunden", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
                    Exit Sub
                End If
                sparte = inzeile.Substring(pos + 1, geslen - pos - 1)
                sparte = sparte.Trim
            End If

            ' =====================
            ' Hauptmodell ermitteln
            ' =====================
            gefunden = inzeile.IndexOf(suchhauptmodell)
            If gefunden >= 0 Then
                hauptmodell = word(inzeile, 3)
            End If

            ' ===================
            ' Submodell ermitteln
            ' ===================
            gefunden = inzeile.IndexOf(suchsubmodell)
            If gefunden >= 0 Or insubmodell = True Then
                insubmodell = True
                submodellanz = submodellanz + 1
                If submodellanz > submodellmaxanz Then
                    antwort = MsgBox("Mehr als " + CStr(submodellmaxanz) + " Submodelle",
                                     MsgBoxStyle.Critical,
                                     "Fehler in Modellübergabe")
                    Exit Sub
                End If

                If submodellanz = 1 Then
                    submodell(submodellanz) = word(inzeile, 3)
                Else
                    submodell(submodellanz) = word(inzeile, 2)
                End If
            End If

            ' ===================
            ' Gültig ab ermitteln
            ' ===================
            gefunden = inzeile.IndexOf(suchgueltig_ab)
            If gefunden >= 0 Then
                pos = inzeile.IndexOf(":")
                If pos < 0 Then
                    MsgBox("Kein Doppelpunkt nach " & suchgueltig_ab & " gefunden", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
                    Exit Sub
                End If
                gueltig_ab = inzeile.Substring(pos + 1, geslen - pos - 1)
                gueltig_ab = gueltig_ab.Trim
                If gueltig_ab.Length <> 10 Then
                    antwort = MsgBox("Gültig ab-Datum falsch", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
                    Exit Sub
                Else
                    If gueltig_ab.Substring(4, 1) <> "." Then
                        zwdatum = gueltig_ab.Substring(8, 2) & "." &
                                  gueltig_ab.Substring(5, 2) & "." &
                                  gueltig_ab.Substring(0, 4)
                        gueltig_ab = zwdatum
                    End If
                End If
            End If

            ' ======================
            ' VPMS-Version ermitteln
            ' ======================
            gefunden = inzeile.IndexOf(suchvpms_version)
            If gefunden >= 0 Then
                pos = inzeile.IndexOf(":")
                If pos < 0 Then
                    antwort = MsgBox("Kein Doppelpunkt nach " & suchvpms_version & " gefunden", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
                    Exit Sub
                End If
                vpms_version = inzeile.Substring(pos + 1, geslen - pos - 1)
                vpms_version = vpms_version.Trim
            End If

            ' ======================
            ' Beschreibung ermitteln
            ' ======================
            If inbeschreibung = True Then
                beschreibunganz = beschreibunganz + 1
                If beschreibunganz <= beschreibungmaxanz Then
                    beschreibung(beschreibunganz) = inzeile.Trim
                End If
            End If

            gefunden = inzeile.IndexOf(suchbeschreibung)
            If gefunden >= 0 Or inbeschreibung = True Then
                inbeschreibung = True
            End If
Weiterlesen:
        Loop

        ' =====================
        ' Eingabefile schließen
        ' =====================
        FileClose(ff)

        ' ==========================================================
        ' Prüfung, ob alle relevanten Daten ermittelt werden konnten
        ' ==========================================================
        If sparte = "X" Then
            MsgBox("Sparte konnte nicht ermittelt werden - Suchbegriff " & suchsparte & " nicht gefunden", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
            Exit Sub
        End If

        If hauptmodell = "X" Then
            MsgBox("Hauptmodell konnte nicht ermittelt werden - Suchbegriff " & suchhauptmodell & " nicht gefunden", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
            Exit Sub
        End If

        If vpms_version = "X" Then
            MsgBox("VPMS_Version konnte nicht ermittelt werden - Suchbegriff " & suchvpms_version & " nicht gefunden", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
            Exit Sub
        End If

        If gueltig_ab = "X" Then
            MsgBox("Gültig-AB konnte nicht ermittelt werden - Suchbegriff " & suchgueltig_ab & " nicht gefunden", MsgBoxStyle.Critical, "Fehler in Modellübergabe")
            Exit Sub
        End If

        ' ==================================================================
        ' Variablenzuweisungen für VPMS-Filecheck Hauptmodell und Submodelle
        ' ==================================================================
        pchauptmodell = hauptmodell
        For i = 1 To submodellanz
            pcsubmodell(i) = submodell(i)
        Next i

        ' ================================================
        ' Prüfung ob PC-File für Hauptmodell vorhanden ist
        ' ================================================
        outfile = path & "\" & pchauptmodell

        vorhanden = My.Computer.FileSystem.FileExists(outfile)
        If vorhanden = False Then
            antwort = MsgBox("PC-File " & pchauptmodell & " ist nicht vorhanden!", MsgBoxStyle.Critical, "FEHLER")
            Exit Sub
        End If

        ' ================================================
        ' Prüfung ob PC-File für Submodelle vorhanden sind
        ' ================================================
        For i = 1 To submodellanz
            outfile = path & "\" & submodell(i)
            vorhanden = My.Computer.FileSystem.FileExists(outfile)
            If vorhanden = False Then
                antwort = MsgBox("PC-File " & submodell(i) & " ist nicht vorhanden!", vbCritical, "FEHLER")
                Exit Sub
            End If
        Next i

        ' =====================
        ' Ausgabefile erstellen
        ' =====================
        outfile = path & "\Uebergabeprotokoll.txt"

        ' ============================================
        ' Wenn Ausgabefile vorhanden ist, dann löschen
        ' ============================================
        vorhanden = My.Computer.FileSystem.FileExists(outfile)
        If vorhanden = True Then
            My.Computer.FileSystem.DeleteFile(outfile)
        End If

        ' ===============================
        ' Ermittlung des aktuellen Datums
        ' ===============================
        datum = Now.Date.ToString
        datum = datum.Substring(0, 10)

        ' ==============================================================
        ' Aufbau des Arraylist für neues konvertiertes Übergabeprotokoll
        ' ==============================================================
        outline.Add("UEBERGABE PER: " & datum & "     VPMS VERSION: " & vpms_version & " FUER SPARTE " & sparte)
        outline.Add(" ")

        hauptmodell = System.IO.Path.GetFileNameWithoutExtension(hauptmodell)

        outline.Add("HAUPTMODELL..: " & hauptmodell & "                         PC-FILE: " & pchauptmodell)

        For i = 1 To submodellanz
            submodell(i) = System.IO.Path.GetFileNameWithoutExtension(submodell(i))
            outline.Add("HAUPTMODELL..: " & hauptmodell & " UNTERMODELL..: " & submodell(i) & " PC-FILE: " & pcsubmodell(i))
        Next i

        outline.Add(" ")
        outline.Add("GUELTIG AB...: " & gueltig_ab)
        outline.Add("GUELTIG BIS..: 31.12.9999")
        outline.Add(" ")
        outline.Add("BESCHREIBUNG.:")

        For i = 1 To beschreibunganz
            outline.Add(beschreibung(i))
        Next i

        ' ==================
        ' Ausgabefile öffnen
        ' ==================
        ff = FreeFile()
        FileOpen(ff, outfile, OpenMode.Output, OpenAccess.Write, OpenShare.Shared)

        ' ======================================
        ' Schreiben des neues Übergabeprotokolls
        ' ======================================
        For Each zwtext In outline
            PrintLine(ff, zwtext)
        Next

        ' =====================
        ' Ausgabefile schließen
        ' =====================
        FileClose(ff)

        ' ===================================
        ' Endemeldung auf dem Schirm ausgeben
        ' ===================================
        antwort = MsgBox("Verarbeitung wurde beendet!")

    End Sub
    Public Function word(ByVal satz As String, ByVal position As Integer) As String

        Dim i, j, k, lenge, zwk As Integer
        Dim ergebnis As String

        ergebnis = ""
        lenge = Len(satz)
        j = 0
        k = 0
        zwk = 0
        For i = 1 To lenge
            If Mid$(satz, i, 1) <> " " Then
                'k ist kz für in wort
                k = 1
            Else
                k = 0
            End If
            If zwk <> k Then
                zwk = k
                If k = 1 Then j = j + 1
            End If
            If k = 1 And position = j Then ergebnis = ergebnis + Mid$(satz, i, 1)
        Next i

        Return (ergebnis)

    End Function

End Class
