Imports Telegram.Bot.Args
Public Class Form1
    Dim WithEvents Bot As Telegram.Bot.TelegramBotClient
    Dim MessagesList As List(Of String) = New List(Of String)
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
        If Not System.IO.Directory.Exists(Application.StartupPath & "\data") Then
            System.IO.Directory.CreateDirectory(Application.StartupPath & "\data")
        End If
        Bot = New Telegram.Bot.TelegramBotClient("583382156:AAFKrdQoGUlLxf-tWXO3HGw-12tSNLu3u7k")
        Bot.StartReceiving()
        Timer1.Start()
    End Sub
    Private Async Sub Bot_OnMessage(sender As Object, e As MessageEventArgs) Handles Bot.OnMessage
        If e.Message.Type = Telegram.Bot.Types.Enums.MessageType.Text Then
            Try
                If Not System.IO.File.Exists(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Banned.txt") Then
                    Dim Message As String = e.Message.Text.ToString()
                    Dim msg As String = Message.ToLower()
                    If Not System.IO.Directory.Exists(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString()) Then
                        System.IO.Directory.CreateDirectory(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString())
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Insulti.txt", "0")
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Bestemmie.txt", "0")
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Svaghi.txt", "0")
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Incazzature.txt", "0")
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Minacce.txt", "0")
                        Timer1.Stop()
                        Timer1.Start()
                        If e.Message.Chat.Id < 0 Then
                            Dim Bestemmie As Decimal = 0
                            Dim Insulti As Decimal = 0
                            Dim Svaghi As Decimal = 0
                            Dim Incazzature As Decimal = 0
                            Dim Minacce As Decimal = 0
                            Dim Chats As Decimal = 0
                            For Each d As String In System.IO.Directory.GetDirectories(Application.StartupPath & "\data")
                                Chats += 1
                                Bestemmie += Decimal.Parse(System.IO.File.ReadAllText(d & "\Bestemmie.txt"))
                                Insulti += Decimal.Parse(System.IO.File.ReadAllText(d & "\Insulti.txt"))
                                Svaghi += Decimal.Parse(System.IO.File.ReadAllText(d & "\Svaghi.txt"))
                                Incazzature += Decimal.Parse(System.IO.File.ReadAllText(d & "\Incazzature.txt"))
                                Minacce += Decimal.Parse(System.IO.File.ReadAllText(d & "\Minacce.txt"))
                            Next
                            Dim Totaleh As String = "Benvenuto su Tuttometro! Fai !info per avere le informazioni relative a questa chat." + vbNewLine + vbNewLine + "Il Tuttometro conta in totale " + Bestemmie.ToString() + " bestemmie, " + Insulti.ToString() + " insulti, " + Svaghi.ToString() + " svaghi, " + Incazzature.ToString() + " incazzature e " + Minacce.ToString() + " minacce in " + Chats.ToString() + " chat totali." + vbNewLine + vbNewLine + "Se vuoi che il contatore non intasi la chat, fai !nomessages. Se vuoi invece resettare tutti i valori della chat, fai !reset"
                            Totaleh = Totaleh.Replace(", in questa chat", " in questa chat.")
                            Totaleh = Totaleh.Replace(" 1 bestemmie, ", " 1 bestemmia,")
                            Totaleh = Totaleh.Replace(", 1 insulti", ", 1 insulto")
                            Totaleh = Totaleh.Replace(", 1 svaghi", ", 1 svago")
                            Totaleh = Totaleh.Replace(", 1 incazzature", ", 1 incazzatura")
                            Totaleh = Totaleh.Replace("e 1 minacce", "e 1 minaccia")
                            Await Bot.SendTextMessageAsync(e.Message.Chat.Id, Totaleh)
                        End If
                    End If
                    Dim AlreadyContained = False
                    For i = 0 To MessagesList.Count - 1
                        Dim msgs As String = MessagesList(i)
                        If msgs.StartsWith(e.Message.Chat.Id.ToString() + " ") Then
                            AlreadyContained = True
                            Dim arr5() As String = Split(msgs)
                            Dim M As Long = Long.Parse(arr5(1))
                            M += 1
                            MessagesList.Remove(i)
                            MessagesList.Remove(msgs)
                            MessagesList.Add(e.Message.Chat.Id.ToString() + " " + M.ToString())
                        End If
                    Next
                    If Not AlreadyContained Then
                        MessagesList.Add(e.Message.Chat.Id.ToString() + " 0")
                    End If
                    Dim AddInsulto As Boolean = False
                    Dim AddBestemmia As Boolean = False
                    Dim AddSvago As Boolean = False
                    Dim AddIncazzatura As Boolean = False
                    Dim AddMinaccia As Boolean = False
                    Dim More As String = ""
                    Dim More1 As String = ""
                    For i = 0 To msg.Length - 1
                        Dim Letter As String = msg(i).ToString()
                        If Letter = "a" Or Letter = "b" Or Letter = "c" Or Letter = "d" Or Letter = "e" Or Letter = "f" Or Letter = "g" Or Letter = "h" Or Letter = "i" Or Letter = "j" Or Letter = "k" Or Letter = "l" Or Letter = "m" Or Letter = "n" Or Letter = "o" Or Letter = "p" Or Letter = "q" Or Letter = "r" Or Letter = "s" Or Letter = "t" Or Letter = "u" Or Letter = "v" Or Letter = "w" Or Letter = "x" Or Letter = "y" Or Letter = "z" Then
                            More += Letter
                        End If
                    Next
                    More1 = More
                    More1 = More1.Replace(" ", "")
                    If msg.EndsWith("hn") Then
                        AddSvago = True
                    End If
                    Dim arr() As String = Split(msg)
                    For i = 0 To arr.Count - 1
                        If arr(i).EndsWith("hn") Then
                            AddSvago = True
                        End If
                    Next
                    If msg.Contains("lal") Or msg.Contains("lel") Or msg.Contains("lil") Or msg.Contains("lol") Or msg.Contains("lul") Then
                        AddSvago = True
                    Else
                        If More.Contains("lal") Or More.Contains("lel") Or More.Contains("lil") Or More.Contains("lol") Or More.Contains("lul") Then
                            AddSvago = True
                        End If
                    End If
                    Dim arr1() As String = Split(More)
                    For i = 0 To arr1.Count - 1
                        If arr1(i).EndsWith("hh") Then
                            AddSvago = True
                        End If
                    Next
                    If Message = Message.ToUpper() Then
                        AddIncazzatura = True
                    End If
                    If More1.Contains("lal") Or More1.Contains("lel") Or More1.Contains("lil") Or More1.Contains("lol") Or More1.Contains("lul") Then
                        AddSvago = True
                    End If
                    If More.Contains("porco dio") Or More.Contains("porca madonna") Or More.Contains("porco satana") Or More.Contains("porco gesù") Or More.Contains("porco gesu'") Or More.Contains("dio cane") Or More.Contains("dio bastardo") Or More.Contains("madonna puttana") Or More.Contains("dio") Then
                        AddBestemmia = True
                    End If
                    If More1.Contains("porcodio") Or More1.Contains("porcamadonna") Or More1.Contains("porcosatana") Or More1.Contains("porcogesù") Or More1.Contains("porcogesu'") Or More1.Contains("diocane") Or More1.Contains("diobastardo") Or More1.Contains("madonnaputtana") Or More.Contains("dio") Then
                        AddBestemmia = True
                    End If
                    If More.Contains("porco allah") Or More.Contains("porca madonna") Or More.Contains("porco satana") Or More.Contains("porco gesù") Or More.Contains("porco gesu'") Or More.Contains("allah cane") Or More.Contains("allah bastardo") Or More.Contains("madonna puttana") Or More.Contains("allah") Then
                        AddBestemmia = True
                    End If
                    If More1.Contains("porcoallah") Or More1.Contains("porcamadonna") Or More1.Contains("porcosatana") Or More1.Contains("porcogesù") Or More1.Contains("porcogesu'") Or More1.Contains("allahcane") Or More1.Contains("allahbastardo") Or More1.Contains("madonnaputtana") Or More.Contains("allah") Then
                        AddBestemmia = True
                    End If
                    If More.Contains("bastardo") Or More.Contains("bastarda") Or More.Contains("puttana") Or More.Contains("troia") Or More.Contains("zoccola") Or More.Contains("troie") Or More.Contains("bastardi") Or More.Contains("bastard") Or More.Contains("puttan") Or More.Contains("coglion") Or More.Contains("coglione") Or More.Contains("stupid") Or More.Contains("muori") Or More.Contains("fanculo") Or More.Contains("fuck") Or More.Contains("fottiti") Or More.Contains("cornuto") Or More.Contains("colione") Or More.Contains("cojone") Or More.Contains("cattiv") Or More.Contains("cretin") Or More.Contains("colion") Or More.Contains("cojon") Or More.Contains("merd") Or More.Contains("shit") Or More.Contains("infame") Or More.Contains("118") Or More.Contains("stronz") Or More.Contains("gay") Or More.Contains("puzz") Or More.Contains("ghei") Then
                        AddInsulto = True
                    End If
                    If More1.Contains("bastardo") Or More1.Contains("bastarda") Or More1.Contains("puttana") Or More1.Contains("troia") Or More1.Contains("zoccola") Or More1.Contains("troie") Or More1.Contains("bastardi") Or More1.Contains("bastard") Or More1.Contains("puttan") Or More1.Contains("coglion") Or More1.Contains("coglione") Or More1.Contains("stupid") Or More1.Contains("muori") Or More1.Contains("fanculo") Or More1.Contains("fuck") Or More1.Contains("fottiti") Or More1.Contains("cornuto") Or More1.Contains("colione") Or More1.Contains("cojone") Or More1.Contains("cattiv") Or More1.Contains("cretin") Or More1.Contains("colion") Or More1.Contains("cojon") Or More1.Contains("merd") Or More1.Contains("shit") Or More1.Contains("infame") Or More1.Contains("118") Or More1.Contains("stronz") Or More1.Contains("gay") Or More1.Contains("puzz") Or More1.Contains("ghei") Then
                        AddInsulto = True
                    End If
                    If More.Contains("dio esiste") Or More.Contains("dio è brav") Or More.Contains("oddio") Or More.Contains("odio") Or More.Contains("oh mio dio") Or More.Contains("dio mio") Or More.Contains("dio santo") Or More.Contains("madonna santa") Or More.Contains("gesù mio") Or More.Contains("dio brav") Or More.Contains("dio fantastico") Or More.Contains("dio meraviglioso") Or More.Contains("dio bell") Or More.Contains("dio stupendo") Or More.Contains("è un dio") Or More.Contains("sono un dio") Or More.Contains("sono un bravo dio") Or More.Contains("dio gentile") Or More.Contains("ultra dio") Then
                        AddBestemmia = False
                    End If
                    If More1.Contains("dioesiste") Or More1.Contains("dioèbrav") Or More1.Contains("oddio") Or More1.Contains("odio") Or More1.Contains("ohmiodio") Or More1.Contains("diomio") Or More1.Contains("diosanto") Or More1.Contains("madonnasanta") Or More1.Contains("gesùmio") Or More1.Contains("diobrav") Or More1.Contains("diofantastico") Or More1.Contains("diomeraviglioso") Or More1.Contains("diobell") Or More1.Contains("diostupendo") Or More1.Contains("èundio") Or More1.Contains("sonoundio") Or More1.Contains("sonounbravodio") Or More1.Contains("diogentile") Or More1.Contains("ultradio") Then
                        AddBestemmia = False
                    End If
                    If More.Contains("collo lungo") Or More.Contains("oracolo") Then
                        AddSvago = False
                    End If
                    If More1.Contains("collolungo") Or More1.Contains("oracolo") Then
                        AddSvago = False
                    End If
                    If More.Contains("porco dio") Or More1.Contains("porcodio") Then
                        AddBestemmia = True
                    End If
                    If More.Contains("porco allah") Or More1.Contains("porcoallah") Then
                        AddBestemmia = True
                    End If
                    If More.Contains("allah esiste") Or More.Contains("allah è brav") Or More.Contains("odallah") Or More.Contains("oallah") Or More.Contains("oh mio allah") Or More.Contains("allah mio") Or More.Contains("allah santo") Or More.Contains("madonna santa") Or More.Contains("gesù mio") Or More.Contains("allah brav") Or More.Contains("allah fantastico") Or More.Contains("allah meraviglioso") Or More.Contains("allah bell") Or More.Contains("allah stupendo") Or More.Contains("è un allah") Or More.Contains("sono un allah") Or More.Contains("sono un bravo allah") Or More.Contains("allah gentile") Or More.Contains("ultra allah") Then
                        AddBestemmia = False
                    End If
                    If More1.Contains("allahesiste") Or More1.Contains("allahèbrav") Or More1.Contains("odallah") Or More1.Contains("oallah") Or More1.Contains("ohmioallah") Or More1.Contains("allahmio") Or More1.Contains("allahsanto") Or More1.Contains("madonnasanta") Or More1.Contains("gesùmio") Or More1.Contains("allahbrav") Or More1.Contains("allahfantastico") Or More1.Contains("allahmeraviglioso") Or More1.Contains("allahbell") Or More1.Contains("allahstupendo") Or More1.Contains("èunallah") Or More1.Contains("sonounallah") Or More1.Contains("sonounbravoallah") Or More1.Contains("allahgentile") Or More1.Contains("ultraallah") Then
                        AddBestemmia = False
                    End If
                    If More.Contains("ammazz") Or More.Contains("suicid") Or More.Contains("uccid") Or More1.Contains("ammazz") Or More1.Contains("suicid") Or More1.Contains("uccid") Or More.Contains("stupr") Or More1.Contains("stupr") Or More.Contains("violent") Or More1.Contains("violent") Or More.Contains("sfond") Or More1.Contains("sfond") Or More.Contains("muori") Or More1.Contains("muori") Or More.Contains("crep") Or More1.Contains("crep") Or More.Contains("spacco") Or More1.Contains("spacco") Or More.Contains("sparati") Or More1.Contains("sparati") Or More1.Contains("ammazo") Or More.Contains("ammazo") Or More.Contains("spaco botilia") Or More1.Contains("spaco botilia") Then
                        AddMinaccia = True
                    End If
                    If More1.Contains("buonodiocane") Then
                        AddBestemmia = True
                    End If
                    If More1.Contains("fantasticodiocane") Then
                        AddBestemmia = True
                    End If
                    If AddIncazzatura Then
                        If e.Message.Text = "." Or e.Message.Text = ".." Or e.Message.Text = "..." Or e.Message.Text.StartsWith("....") Then
                            AddIncazzatura = False
                        End If
                    End If
                    If e.Message.Text = "" Or More = "" Or More1 = "" Or More = " " Then
                        AddIncazzatura = False
                    End If
                    Dim Totale As String = "Il Tuttometro conta "
                    If AddIncazzatura Then
                        If AddSvago Then
                            AddIncazzatura = False
                        End If
                        If Not AddBestemmia And Not AddInsulto And Not AddMinaccia Then
                            AddIncazzatura = False
                        End If
                    End If
                    If AddInsulto Then
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Insulti.txt", Decimal.Parse(System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Insulti.txt")) + 1)
                        Totale += System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Insulti.txt") + " insulti, "
                    End If
                    If AddBestemmia Then
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Bestemmie.txt", Decimal.Parse(System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Bestemmie.txt")) + 1)
                        Totale += System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Bestemmie.txt") + " bestemmie, "
                    End If
                    If AddSvago Then
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Svaghi.txt", Decimal.Parse(System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Svaghi.txt")) + 1)
                        Totale += System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Svaghi.txt") + " svaghi, "
                    End If
                    If AddIncazzatura Then
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Incazzature.txt", Decimal.Parse(System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Incazzature.txt")) + 1)
                        Totale += System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Incazzature.txt") + " incazzature, "
                    End If
                    If AddMinaccia Then
                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Minacce.txt", Decimal.Parse(System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Minacce.txt")) + 1)
                        Totale += System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Minacce.txt") + " minacce, "
                    End If
                    If Not Totale = "Il Tuttometro conta " Then
                        Totale += "in questa chat"
                        Totale = Totale.Replace(", in questa chat", " in questa chat.")
                        Totale = Totale.Replace(" 1 bestemmie", " 1 bestemmia")
                        Totale = Totale.Replace(", 1 bestemmie", ", 1 bestemmia")
                        Totale = Totale.Replace(" 1 svaghi", " 1 svago")
                        Totale = Totale.Replace(", 1 svaghi", ", 1 svago")
                        Totale = Totale.Replace(" 1 incazzatura", " 1 incazzatura")
                        Totale = Totale.Replace(", 1 incazzature", ", 1 incazzatura")
                        Totale = Totale.Replace(" 1 minacce", " 1 minaccia")
                        Totale = Totale.Replace(", 1 minacce", ", 1 minaccia")
                        Totale = Totale.Replace(" 1 insulti", " 1 insulto")
                        Totale = Totale.Replace(", 1 insulto", ", 1 insulto")
                        If Totale.Contains("666 bestemmie") Then
                            Totale += " Satana approves."
                        End If
                        If Totale.Contains("666 insulti") Then
                            Totale += " Satana approves."
                        End If
                        If Totale.Contains("666 incazzature") Then
                            Totale += " Satana approves."
                        End If
                        If Totale.Contains("666 minacce") Then
                            Totale += " Satana approves."
                        End If
                        If Totale.Contains("666 svaghi") Then
                            Totale += " Satana approves."
                        End If
                        If Totale.Contains("777 bestemmie") Then
                            Totale += " Dark Polo Gang approves."
                        End If
                        If Totale.Contains("777 insulti") Then
                            Totale += " Dark Polo Gang approves."
                        End If
                        If Totale.Contains("777 incazzature") Then
                            Totale += " Dark Polo Gang approves."
                        End If
                        If Totale.Contains("777 minacce") Then
                            Totale += " Dark Polo Gang approves."
                        End If
                        If Totale.Contains("777 svaghi") Then
                            Totale += " Dark Polo Gang approves."
                        End If
                        If Not System.IO.File.Exists(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\LockMessages.txt") Then
                            Await Bot.SendTextMessageAsync(e.Message.Chat.Id, Totale, Telegram.Bot.Types.Enums.ParseMode.Default, False, False, e.Message.MessageId)
                        End If
                    End If
                    ' Dim Ciao As String = ""
                    'Try
                    '  Ciao = System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Logs.txt")
                    'Catch ex As Exception
                    ' Ciao = ""
                    'End Try
                    'If Ciao = "" Then
                    ' Ciao = "[" + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString() + "] [" + e.Message.From.Username + "] " + e.Message.From.FirstName + " " + e.Message.From.LastName + ": " + e.Message.Text.ToString()
                    'Else
                    ' Ciao = Ciao + vbNewLine + "[" + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString() + "] [" + e.Message.From.Username + "] " + e.Message.From.FirstName + " " + e.Message.From.LastName + ": " + e.Message.Text.ToString()
                    ' End If
                    'System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Logs.txt", Ciao)
                    If msg.StartsWith("!info") Then
                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Informazioni relative a questa chat:" + vbNewLine + vbNewLine +
                                                 "Insulti: " + System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Insulti.txt") + vbNewLine +
                                                 "Bestemmie: " + System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Bestemmie.txt") + vbNewLine +
                                                 "Svaghi: " + System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Svaghi.txt") + vbNewLine +
                                                 "Incazzature: " + System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Incazzature.txt") + vbNewLine +
                                                 "Minacce: " + System.IO.File.ReadAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Minacce.txt") + vbNewLine + vbNewLine +
                                                 "Per maggiori informazioni, contatta il creatore del bot: @lexishere." + vbNewLine +
                                                 "Per visionare tutti i miei progetti, entra in: @progettizlex." + vbNewLine +
                                                 "Per parlare con i membri del gruppo ufficiale, entra in: @progettizlexgroup." + vbNewLine + vbNewLine +
                                                 "Se vuoi che il contatore non intasi la chat, fai !nomessages. Se vuoi invece resettare tutti i valori della chat, fai !reset")
                    ElseIf msg = "/start" Or msg = "/start@tuttometrobot" Or msg = "!start" Or msg = "!start@tuttometrobot" Then
                        Dim Bestemmie As Decimal = 0
                        Dim Insulti As Decimal = 0
                        Dim Svaghi As Decimal = 0
                        Dim Incazzature As Decimal = 0
                        Dim Minacce As Decimal = 0
                        Dim Chats As Decimal = 0
                        For Each d As String In System.IO.Directory.GetDirectories(Application.StartupPath & "\data")
                            Chats += 1
                            Bestemmie += Decimal.Parse(System.IO.File.ReadAllText(d & "\Bestemmie.txt"))
                            Insulti += Decimal.Parse(System.IO.File.ReadAllText(d & "\Insulti.txt"))
                            Svaghi += Decimal.Parse(System.IO.File.ReadAllText(d & "\Svaghi.txt"))
                            Incazzature += Decimal.Parse(System.IO.File.ReadAllText(d & "\Incazzature.txt"))
                            Minacce += Decimal.Parse(System.IO.File.ReadAllText(d & "\Minacce.txt"))
                        Next
                        Dim Totaleh As String = "Benvenuto su Tuttometro! Fai !info per avere le informazioni relative a questa chat." + vbNewLine + vbNewLine + "Il Tuttometro conta in totale " + Bestemmie.ToString() + " bestemmie, " + Insulti.ToString() + " insulti, " + Svaghi.ToString() + " svaghi, " + Incazzature.ToString() + " incazzature e " + Minacce.ToString() + " minacce in " + Chats.ToString() + " chat totali." + vbNewLine + vbNewLine + "Se vuoi che il contatore non intasi la chat, fai !nomessages. Se vuoi invece resettare tutti i valori della chat, fai !reset"
                        Totaleh = Totaleh.Replace(", in questa chat", " in questa chat.")
                        Totaleh = Totaleh.Replace(" 1 bestemmie, ", " 1 bestemmia,")
                        Totaleh = Totaleh.Replace(", 1 insulti", ", 1 insulto")
                        Totaleh = Totaleh.Replace(", 1 svaghi", ", 1 svago")
                        Totaleh = Totaleh.Replace(", 1 incazzature", ", 1 incazzatura")
                        Totaleh = Totaleh.Replace("e 1 minacce", "e 1 minaccia")
                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, Totaleh)
                    ElseIf msg.StartsWith("!ai") Then
                        Dim Other As String = msg
                        Other = Other.Replace("!ai ", "")
                        Dim Other1 As String = Other
                        Other1 = Other1.Replace(" ", "")
                        If Other.StartsWith("ciao") Or Other1.StartsWith("ciao") Then
                            If Not e.Message.From.FirstName = "" And Not e.Message.From.LastName = "" Then
                                Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Ciao " + e.Message.From.FirstName + " " + e.Message.From.LastName + ".")
                            ElseIf Not e.Message.From.FirstName = "" Then
                                Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Ciao " + e.Message.From.FirstName + ".")
                            Else
                                Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Ciao " + e.Message.From.Username + ".")
                            End If
                        End If
                    ElseIf msg.StartsWith("!flood") Then
                        If e.Message.From.Username = "lexishere" Then
                            Try
                                Dim Times As Decimal = arr(1)
                                Dim Lol As String = e.Message.Text.ToLower()
                                Lol = Lol.Replace("!flood " + arr(1) + " ", "")
                                If Not Lol = "" And Not Lol.Replace(" ", "") = "" Then
                                    For i = 0 To Times - 1
                                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, Lol)
                                    Next
                                End If
                            Catch ex As Exception
                                Bot.SendTextMessageAsync(e.Message.Chat.Id, "Sintassi del comando non corretta.")
                            End Try
                        End If
                    ElseIf msg = "!ban" Then
                        If e.Message.From.Username = "lexishere" And e.Message.Chat.Id < 0 Then
                            System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Banned.txt", "")
                            Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Ho bannato con successo questa chat. Da questo momento in poi questa chat per me non esiste più, addio per sempre. ID chat: " + e.Message.Chat.Id.ToString())
                            Await Bot.LeaveChatAsync(e.Message.Chat.Id)
                        End If
                    ElseIf msg.StartsWith("!global") Then
                        If e.Message.From.Username = "lexishere" Then
                            Dim Lol As String = e.Message.Text
                            Lol = Lol.Replace("!global", "")
                            For Each d As String In System.IO.Directory.GetDirectories(Application.StartupPath & "\data")
                                Await Bot.SendTextMessageAsync(Long.Parse(d.Replace(Application.StartupPath & "\data\", "")), Lol)
                            Next
                        End If
                    ElseIf msg = "!nomessages" Then
                        Dim canContinue As Boolean = True
                        For Each s As Telegram.Bot.Types.ChatMember In Await Bot.GetChatAdministratorsAsync(e.Message.Chat.Id)
                            If canContinue Then
                                If s.User.Id = e.Message.From.Id Or s.User.Username = "lexishere" Then
                                    If Not System.IO.File.Exists(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\LockMessages.txt") Then
                                        canContinue = False
                                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Da ora in poi non invierò più messaggi del contatore fino al nuovo ordine di !nomessages. Buona fortuna!")
                                        System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\LockMessages.txt", "")
                                    Else
                                        canContinue = False
                                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Rieccomi qua! Adesso posso inviare i messaggi del contatore.")
                                        System.IO.File.Delete(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\LockMessages.txt")
                                    End If
                                End If
                            End If
                        Next
                        If canContinue Then
                            If e.Message.From.Username = "lexishere" Then
                                If Not System.IO.File.Exists(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\LockMessages.txt") Then
                                    canContinue = False
                                    Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Da ora in poi non invierò più messaggi del contatore fino al nuovo ordine di !nomessages. Buona fortuna!")
                                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\LockMessages.txt", "")
                                Else
                                    canContinue = False
                                    Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Rieccomi qua! Adesso posso inviare i messaggi del contatore.")
                                    System.IO.File.Delete(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\LockMessages.txt")
                                End If
                            End If
                        End If
                    ElseIf msg = "!reset" Then
                        Dim canContinue As Boolean = True
                        For Each s As Telegram.Bot.Types.ChatMember In Await Bot.GetChatAdministratorsAsync(e.Message.Chat.Id)
                            If canContinue Then
                                If s.User.Id = e.Message.From.Id Or s.User.Username = "lexishere" Or e.Message.From.Username = "lexishere" Then
                                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Insulti.txt", "0")
                                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Bestemmie.txt", "0")
                                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Svaghi.txt", "0")
                                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Incazzature.txt", "0")
                                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Minacce.txt", "0")
                                    canContinue = False
                                    Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Ho resettato tutti i valori riguardanti questo gruppo. Buona fortuna!")
                                End If
                            End If
                        Next
                        If canContinue Then
                            If e.Message.From.Username = "lexishere" Then
                                System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Insulti.txt", "0")
                                System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Bestemmie.txt", "0")
                                System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Svaghi.txt", "0")
                                System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Incazzature.txt", "0")
                                System.IO.File.WriteAllText(Application.StartupPath & "\data\" + e.Message.Chat.Id.ToString() + "\Minacce.txt", "0")
                                canContinue = False
                                Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Ho resettato tutti i valori riguardanti questo gruppo. Buona fortuna!")
                            End If
                        End If
                    ElseIf msg = "!globalreset" Then
                        For Each d As String In System.IO.Directory.GetDirectories(Application.StartupPath & "\data")
                            System.IO.File.WriteAllText(d & "\Bestemmie.txt", "0")
                            System.IO.File.WriteAllText(d & "\Insulti.txt", "0")
                            System.IO.File.WriteAllText(d & "\Minacce.txt", "0")
                            System.IO.File.WriteAllText(d & "\Incazzature.txt", "0")
                            System.IO.File.WriteAllText(d & "\Svaghi.txt", "0")
                        Next
                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Ho resettato tutti i valori di tutte le chat!")
                    ElseIf msg.StartsWith("!id") Then
                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Il tuo ID è: " + e.Message.From.Id.ToString(), Telegram.Bot.Types.Enums.ParseMode.Default, False, False, e.Message.MessageId)
                    End If
                    If msg.Contains("bestemmiometro") Or More1.Contains("bestemmiometro") Then
                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "Fanculo Bestemmiometro, io sono molto meglio. Anzi no, crediti a @SilverOS per Bestemmiometro e a me per questo bel fork.", Telegram.Bot.Types.Enums.ParseMode.Default, False, False, e.Message.MessageId)
                    End If
                    If msg.ToLower().Contains("è stato") And msg.ToLower().Contains("mutato") Then
                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "SMUTATE STO RAGAZZO DIO CANEEEEEEE, ERA COSI' GIOVANE...", Telegram.Bot.Types.Enums.ParseMode.Default, False, False, e.Message.MessageId)
                    End If
                    If msg.Contains("L'ho mutato") Then
                        Await Bot.SendTextMessageAsync(e.Message.Chat.Id, "SMUTATE STO RAGAZZO DIO CANEEEEEEE, ERA COSI' GIOVANE...", Telegram.Bot.Types.Enums.ParseMode.Default, False, False, e.Message.MessageId)
                    End If
                Else
                    Await Bot.LeaveChatAsync(e.Message.Chat.Id)
                End If
            Catch ex As Exception
            End Try
        End If
    End Sub
    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Bot.StopReceiving()
    End Sub
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Bot.StopReceiving()
    End Sub
    Private Sub Bot_OnMessageEdited(sender As Object, e As MessageEventArgs) Handles Bot.OnMessageEdited
        Bot_OnMessage(sender, e)
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        For i = 0 To MessagesList.Count - 1
            Try
                Dim Message As String = MessagesList(i)
                Dim arr() As String = Split(Message)
                Dim ChatID As Long = Long.Parse(arr(0))
                Dim Messages As Long = Long.Parse(arr(1))
                If Messages >= 12 And ChatID < 0 Then
                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + ChatID.ToString() + "\Banned.txt", "")
                    Bot.SendTextMessageAsync(ChatID, "Ho bannato con successo questa chat. Da questo momento in poi questa chat per me non esiste più, addio per sempre. ID chat: " + ChatID.ToString())
                    Bot.LeaveChatAsync(ChatID)
                End If
                If Messages >= 10 And ChatID > 0 Then
                    System.IO.File.WriteAllText(Application.StartupPath & "\data\" + ChatID.ToString() + "\Banned.txt", "")
                    Bot.SendTextMessageAsync(ChatID, "Ho bannato con successo questa chat. Da questo momento in poi questa chat per me non esiste più, addio per sempre. ID chat: " + ChatID.ToString())
                    Bot.LeaveChatAsync(ChatID)
                End If
                MessagesList.Remove(i)
                MessagesList.Remove(Message)
            Catch ex As Exception
            End Try
        Next
    End Sub
End Class