Imports System

Module ConMain
    ' --- Data Structures ---
    Structure Quadrant
        Dim Klingons As Integer
        Dim Starbases As Integer
        Dim Stars As Integer
        Dim Scanned As Boolean
    End Structure

    ' --- Game State Variables ---
    Dim galaxy(7, 7) As Quadrant
    Dim sectorMap(7, 7) As Char
    
    ' Position trackers
    Dim quadX As Integer, quadY As Integer       ' Where we are in the Galaxy (0-7)
    Dim entX As Integer, entY As Integer         ' Where we are inside the current Quadrant (0-7)
    
    ' Combat & Resource Parameters
    Dim enterpriseEnergy As Integer = 3000
    Dim photonTorpedoes As Integer = 10
    Dim totalKlingons As Integer = 0
    Dim gameOver As Boolean = False

    Sub Main()
        Console.Title = "Star Trek: Galactic Strategic Command (.NET)"
        SetupGalaxy()
        EnterQuadrant(quadX, quadY)
        IntroSequence()

        ' Master Game Loop
        While Not gameOver
            DrawTacticalMap()
            DisplayStatus()
            ProcessCommand()
            CheckGameConditions()
        End While

        Console.WriteLine()
        Console.WriteLine("Press any key to exit the bridge matrix...")
        Console.ReadKey()
    End Sub

    Sub SetupGalaxy()
        Dim rand As New Random()
        totalKlingons = 0

        ' Initialize the 8x8 Galaxy Grid
        For y As Integer = 0 To 7
            For x As Integer = 0 To 7
                Dim q As New Quadrant With {
                    .Klingons = 0,
                    .Starbases = 0,
                    .Stars = rand.Next(1, 6),
                    .Scanned = False
                }

                If rand.Next(0, 100) < 20 Then
                    q.Klingons = rand.Next(1, 3)
                    totalKlingons += q.Klingons
                End If

                If rand.Next(0, 100) < 4 Then
                    q.Starbases = 1
                End If

                galaxy(x, y) = q
            Next
        Next

        If totalKlingons = 0 Then 
            galaxy(3, 3).Klingons = 1 
            totalKlingons = 1
        End If
        galaxy(rand.Next(0, 8), rand.Next(0, 8)).Starbases = 1

        quadX = rand.Next(0, 8)
        quadY = rand.Next(0, 8)
        galaxy(quadX, quadY).Scanned = True
    End Sub

    Sub EnterQuadrant(qX As Integer, qY As Integer)
        Dim rand As New Random()
        quadX = qX
        quadY = qY
        galaxy(quadX, quadY).Scanned = True

        For y As Integer = 0 To 7
            For x As Integer = 0 To 7
                sectorMap(x, y) = "."c
            Next
        Next

        entX = rand.Next(0, 8)
        entY = rand.Next(0, 8)
        sectorMap(entX, entY) = "E"c

        Dim kCount As Integer = galaxy(quadX, quadY).Klingons
        While kCount > 0
            Dim kX As Integer = rand.Next(0, 8)
            Dim kY As Integer = rand.Next(0, 8)
            If sectorMap(kX, kY) = "."c Then
                sectorMap(kX, kY) = "K"c
                kCount -= 1
            End If
        End While

        Dim bCount As Integer = galaxy(quadX, quadY).Starbases
        While bCount > 0
            Dim bX As Integer = rand.Next(0, 8)
            Dim bY As Integer = rand.Next(0, 8)
            If sectorMap(bX, bY) = "."c Then
                sectorMap(bX, bY) = "B"c
                bCount -= 1
            End If
        End While

        Dim sCount As Integer = galaxy(quadX, quadY).Stars
        While sCount > 0
            Dim sX As Integer = rand.Next(0, 8)
            Dim sY As Integer = rand.Next(0, 8)
            If sectorMap(sX, sY) = "."c Then
                sectorMap(sX, sY) = "*"c
                sCount -= 1
            End If
        End While
    End Sub

    Sub IntroSequence()
        Console.ForegroundColor = ConsoleColor.Cyan
        Console.WriteLine("=========================================================")
        Console.WriteLine("     G A L A C T I C   S T A R   T R E K :   V B . N E T ")
        Console.WriteLine("=========================================================")
        Console.ForegroundColor = ConsoleColor.White
        Console.WriteLine($"  Emergency Directive: {totalKlingons} Klingon Battlecruisers detected.")
        Console.WriteLine("  You must scour the 8x8 matrix and neutralize all threats.")
        Console.WriteLine("  Look for Starbases [B] to refuel when structural energy runs low.")
        Console.WriteLine()
        Console.Write("Press any key to drop out of maximum Warp...")
        Console.ReadKey()
    End Sub

    Sub DrawTacticalMap()
        Console.Clear()
        Console.ForegroundColor = ConsoleColor.Green
        Console.WriteLine("    Short Range Scan (Sector)        Long Range Matrix Sensors")
        Console.WriteLine("    0 1 2 3 4 5 6 7                 +-----------------------+")

        For y As Integer = 0 To 7
            Console.ForegroundColor = ConsoleColor.Green
            Console.Write($"  {y} | ")
            For x As Integer = 0 To 7
                Dim sym As Char = sectorMap(x, y)
                Select Case sym
                    Case "E"c : Console.ForegroundColor = ConsoleColor.Cyan
                    Case "K"c : Console.ForegroundColor = ConsoleColor.Red
                    Case "B"c : Console.ForegroundColor = ConsoleColor.Blue
                    Case "*"c : Console.ForegroundColor = ConsoleColor.Yellow
                    Case Else : Console.ForegroundColor = ConsoleColor.DarkGray
                End Select
                Console.Write(sym & " ")
            Next
            
            Console.ForegroundColor = ConsoleColor.Green
            Console.Write($"|               {y} | ")
            For gx As Integer = 0 To 7
                If Math.Abs(gx - quadX) <= 1 AndAlso Math.Abs(y - quadY) <= 1 Then
                    galaxy(gx, y).Scanned = True
                    Dim q As Quadrant = galaxy(gx, y)
                    Console.ForegroundColor = If(gx = quadX AndAlso y = quadY, ConsoleColor.Cyan, ConsoleColor.White)
                    Console.Write($"{q.Klingons}{q.Starbases}{q.Stars} ")
                ElseIf galaxy(gx, y).Scanned Then
                    Dim q As Quadrant = galaxy(gx, y)
                    Console.ForegroundColor = ConsoleColor.DarkGray
                    Console.Write($"{q.Klingons}{q.Starbases}{q.Stars} ")
                Else
                    Console.ForegroundColor = ConsoleColor.DarkBlue
                    Console.Write("/// ")
                End If
            Next
            Console.ForegroundColor = ConsoleColor.Green
            Console.WriteLine("|")
        Next
        Console.WriteLine("  +-----------------+               +-----------------------+")
        Console.ResetColor()
    End Sub

    Sub DisplayStatus()
        Console.ForegroundColor = ConsoleColor.White
        Console.Write($"[Current Position] : Quadrant [{quadX},{quadY}]  Sector [{entX},{entY}]")
        Console.ForegroundColor = ConsoleColor.Cyan
        Console.Write($"   [Energy]   : {enterpriseEnergy} GJ")
        Console.ForegroundColor = ConsoleColor.Magenta
        Console.WriteLine($"   [Torpedoes]: {photonTorpedoes}")
        Console.ForegroundColor = ConsoleColor.Red
        Console.Write($"[Klingons Remaining In Galaxy]: {totalKlingons}")
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.WriteLine($"         [Local Threats]: {galaxy(quadX, quadY).Klingons}")
        Console.ResetColor()
        Console.WriteLine(New String("-"c, 69))
        Console.WriteLine("Commands: [1] Warp (Cross-Quadrant)  [2] Thrusters (Local)  [3] Phasers  [4] Torpedo")
        Console.Write("Helm command, Captain: ")
    End Sub

    Sub ProcessCommand()
        Select Case Console.ReadLine()
            Case "1" : HyperWarpDrive()
            Case "2" : LocalSublightThrusters()
            Case "3" : FirePhasers()
            Case "4" : FirePhotonTorpedo()
            Case Else
                Console.WriteLine("Command rejected by operations desk.")
                Threading.Thread.Sleep(800)
        End Select
    End Sub

    Sub HyperWarpDrive()
        Console.Write("Enter Destination Quadrant X (0-7): ")
        Dim targetQX As Integer, targetQY As Integer
        If Integer.TryParse(Console.ReadLine(), targetQX) Then
            Console.Write("Enter Destination Quadrant Y (0-7): ")
            If Integer.TryParse(Console.ReadLine(), targetQY) Then
                If targetQX >= 0 AndAlso targetQX <= 7 AndAlso targetQY >= 0 AndAlso targetQY <= 7 Then
                    Dim cost As Integer = 200
                    If enterpriseEnergy >= cost Then
                        enterpriseEnergy -= cost
                        EnterQuadrant(targetQX, targetQY)
                    Else
                        Console.WriteLine("Insufficient plasma reserves for hyperwarp calculation!")
                        Threading.Thread.Sleep(1000)
                    End If
                End If
            End If
        End If
    End Sub

    Sub LocalSublightThrusters()
        Console.Write("Enter Sector Target X (0-7): ")
        Dim tx As Integer, ty As Integer
        If Integer.TryParse(Console.ReadLine(), tx) Then
            Console.Write("Enter Sector Target Y (0-7): ")
            If Integer.TryParse(Console.ReadLine(), ty) Then
                If tx >= 0 AndAlso tx <= 7 AndAlso ty >= 0 AndAlso ty <= 7 Then
                    Dim destSign As Char = sectorMap(tx, ty)
                    If destSign = "."c Then
                        sectorMap(entX, entY) = "."c
                        entX = tx
                        entY = ty
                        sectorMap(entX, entY) = "E"c
                        enterpriseEnergy -= 40
                    Else
                        ElseSublightInterception(destSign)
                    End If
                End If
            End If
        End If
    End Sub

    Sub ElseSublightInterception(destSign As Char)
        If destSign = "B"c Then
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine("Docking sequence confirmed. Batteries charged, Torpedo bays restocked.")
            enterpriseEnergy = 3000
            photonTorpedoes = 10
            Console.ResetColor()
            Threading.Thread.Sleep(2000)
        Else
            Console.WriteLine("Navigation warning: Collision trajectory averted.")
            Threading.Thread.Sleep(1000)
        End If
    End Sub

    Sub FirePhasers()
        If galaxy(quadX, quadY).Klingons = 0 Then
            Console.WriteLine("Sensors track zero targets in this vector, Captain.")
            Threading.Thread.Sleep(1000)
            Exit Sub
        End If

        Console.Write("Enter phaser energy discharge amount (GJ): ")
        Dim amount As Integer
        If Integer.TryParse(Console.ReadLine(), amount) AndAlso amount <= enterpriseEnergy AndAlso amount > 0 Then
            enterpriseEnergy -= amount

            For y As Integer = 0 To 7
                For x As Integer = 0 To 7
                    If sectorMap(x, y) = "K"c Then
                        Console.ForegroundColor = ConsoleColor.Red
                        Console.WriteLine($"Target lock at [{x},{y}] sustained structural impact.")
                        sectorMap(x, y) = "."c
                        Dim q As Quadrant = galaxy(quadX, quadY)
                        q.Klingons -= 1
                        totalKlingons -= 1
                        galaxy(quadX, quadY) = q
                    End If
                Next
            Next
            Console.ResetColor()
            Threading.Thread.Sleep(1800)
        End If
    End Sub

    Sub FirePhotonTorpedo()
        If photonTorpedoes <= 0 Then
            Console.WriteLine("Torpedo bays empty!")
            Threading.Thread.Sleep(1000)
            Exit Sub
        End If

        Console.Write("Enter firing trajectory angle vector X (0-7): ")
        Dim targetX As Integer, targetY As Integer
        If Integer.TryParse(Console.ReadLine(), targetX) Then
            Console.Write("Enter firing trajectory angle vector Y (0-7): ")
            If Integer.TryParse(Console.ReadLine(), targetY) Then
                photonTorpedoes -= 1

                If sectorMap(targetX, targetY) = "K"c Then
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine("CRITICAL DIRECT HIT: Target destroyed.")
                    sectorMap(targetX, targetY) = "."c
                    Dim q As Quadrant = galaxy(quadX, quadY)
                    q.Klingons -= 1
                    totalKlingons -= 1
                    galaxy(quadX, quadY) = q
                Else
                    Console.ForegroundColor = ConsoleColor.Yellow
                    Console.WriteLine($"Torpedo impacted sector coordinate environment: {sectorMap(targetX, targetY)}")
                End If
                Console.ResetColor()
                Threading.Thread.Sleep(1500)
            End If
        End If
    End Sub

    Sub CheckGameConditions()
        If totalKlingons <= 0 Then
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Green
            Console.WriteLine("=========================================================================")
            Console.WriteLine(" THE GALAXY IS CLEANSED: All remaining threats completely terminated.    ")
            Console.WriteLine(" Excellent tactical response, Captain. Returning to Earth spacedock.     ")
            Console.WriteLine("=========================================================================")
            gameOver = True
            Exit Sub
        End If

        If galaxy(quadX, quadY).Klingons > 0 Then
            Dim rand As New Random()
            Dim damage As Integer = galaxy(quadX, quadY).Klingons * rand.Next(40, 120)
            Console.ForegroundColor = ConsoleColor.DarkRed
            Console.WriteLine($"SHIELD IMPACT ALERT: Local Klingon hostiles hit hull for {damage} GJ damage.")
            enterpriseEnergy -= damage
            Console.ResetColor()
            Threading.Thread.Sleep(1500)
        End If

        If enterpriseEnergy <= 0 Then
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine("=========================================================================")
            Console.WriteLine(" STRUCTURAL FAILURES IMMINENT: Ship engine matrix has collapsed.         ")
            Console.WriteLine(" The Enterprise has been lost. System failure.                           ")
            Console.WriteLine("=========================================================================")
            gameOver = True
        End If
    End Sub
End Module
