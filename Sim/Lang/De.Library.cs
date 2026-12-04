namespace ByteMemory.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Library = new()
    {
        // ---------- Chapter names (Level.Chapter; compare in English, show via Loc.T) ----------
        ["Basics"] = "Grundlagen",
        ["Memory"] = "Speicher",

        // ---------- Chip summaries ----------
        ["Y is 0 only when A and B are both 1, otherwise 1. \"Not AND\": every other gate can be built from NANDs."] =
            "Y ist nur dann 0, wenn A und B beide 1 sind, sonst 1. „Nicht UND“: Jedes andere Gatter lässt sich aus NANDs bauen.",
        ["Flips the signal: Y is 1 when A is 0, and 0 when A is 1."] =
            "Kehrt das Signal um: Y ist 1, wenn A 0 ist, und 0, wenn A 1 ist.",
        ["Y is 1 only when A and B are both 1."] =
            "Y ist nur dann 1, wenn A und B beide 1 sind.",
        ["Y is 1 when A or B (or both) is 1."] =
            "Y ist 1, wenn A oder B (oder beide) 1 ist.",
        ["Y is 1 only when A and B are both 0. \"Not OR\": like NAND, every other gate can be built from NORs."] =
            "Y ist nur dann 1, wenn A und B beide 0 sind. „Nicht ODER“: Wie bei NAND lässt sich jedes andere Gatter aus NORs bauen.",
        ["Y is 1 when A and B differ, 0 when they are the same."] =
            "Y ist 1, wenn sich A und B unterscheiden, und 0, wenn sie gleich sind.",
        ["Y is 1 when A and B are the same, 0 when they differ. An equality check for one bit."] =
            "Y ist 1, wenn A und B gleich sind, und 0, wenn sie sich unterscheiden. Ein Gleichheitstest für ein Bit.",
        ["Adds two bits. SUM is the low bit of A + B, CARRY is 1 when both are 1 (1 + 1 = 10 in binary)."] =
            "Addiert zwei Bits. SUM ist das niedrige Bit von A + B, CARRY ist 1, wenn beide 1 sind (1 + 1 = 10 im Binärsystem).",
        ["Adds three bits: A + B + CIN. SUM is the low bit, COUT the carry into the next column."] =
            "Addiert drei Bits: A + B + CIN. SUM ist das niedrige Bit, COUT der Übertrag in die nächste Stelle.",
        ["A switch: OUT follows A when SEL is 0, and B when SEL is 1."] =
            "Ein Umschalter: OUT folgt A, wenn SEL 0 ist, und B, wenn SEL 1 ist.",
        ["Adds two 2-bit numbers (0 to 3 each). A0 and B0 are the low bits; S2 S1 S0 is the sum (0 to 6)."] =
            "Addiert zwei 2-Bit-Zahlen (jeweils 0 bis 3). A0 und B0 sind die niedrigen Bits; S2 S1 S0 ist die Summe (0 bis 6).",
        ["EQ is 1 when the 3-bit numbers A and B are equal."] =
            "EQ ist 1, wenn die 3-Bit-Zahlen A und B gleich sind.",
        ["Memory: on each clock tick, stores D. Q shows what D was one tick ago."] =
            "Speicher: Speichert bei jedem Takt D. Q zeigt, was D einen Takt zuvor war.",
        ["Memory: on each clock tick where T is 1, Q flips. When T is 0, Q stays."] =
            "Speicher: Bei jedem Takt, in dem T 1 ist, kippt Q. Ist T 0, bleibt Q, wie es ist.",
        ["Memory: on a tick where LOAD is 1, stores D. Otherwise Q keeps its value."] =
            "Speicher: Speichert D in einem Takt, in dem LOAD 1 ist. Sonst behält Q seinen Wert.",
        ["Memory: a 2-bit counter. On each tick where EN is 1, Q1 Q0 counts up by one (0, 1, 2, 3, then back to 0)."] =
            "Speicher: ein 2-Bit-Zähler. Bei jedem Takt, in dem EN 1 ist, zählt Q1 Q0 um eins hoch (0, 1, 2, 3, dann wieder 0).",
        ["The clock signal: 0 while the logic settles, then a short pulse of 1 on every tick. With it, NAND gates wired in loops can remember, just like a REG."] =
            "Das Taktsignal: 0, während sich die Logik einschwingt, dann bei jedem Takt ein kurzer 1-Impuls. Damit können NAND-Gatter, die in Schleifen verschaltet sind, sich etwas merken – genau wie ein REG.",

        // ---------- Level titles ----------
        ["Sandbox"] = "Sandbox",

        // ---------- Contract contacts (names stay, roles translated) ----------
        ["Sal Moreno, owner"] = "Sal Moreno, Inhaber",
        ["Eli Hart, firmware"] = "Eli Hart, Firmware",
        ["Bea Lindqvist, cabinet hardware"] = "Bea Lindqvist, Gehäuse-Hardware",

        // ---------- Lesson descriptions ----------
        ["Every chip starts with a single gate. A NAND outputs 0 only when both of its inputs are 1.\n\nBuild a NOT: OUT must always be the opposite of A. The coach on the board will walk you through it."] =
            "Jeder Chip beginnt mit einem einzigen Gatter. Ein NAND gibt nur dann 0 aus, wenn beide Eingänge 1 sind.\n\nBau ein NOT: OUT muss immer das Gegenteil von A sein. Der Coach auf der Platine führt dich Schritt für Schritt durch.",
        ["OUT is 1 only when A and B are both 1.\n\nYou now have NOT. NAND means \"not AND\"..."] =
            "OUT ist nur dann 1, wenn A und B beide 1 sind.\n\nDu hast jetzt NOT. NAND bedeutet „nicht UND“ …",
        ["OUT is 1 when A or B (or both) is 1.\n\nHint: A OR B is the same as NOT(NOT A AND NOT B)."] =
            "OUT ist 1, wenn A oder B (oder beide) 1 ist.\n\nTipp: A OR B ist dasselbe wie NOT(NOT A AND NOT B).",
        ["OUT is 1 only when A and B are both 0.\n\nNOR means \"not OR\", just as NAND means \"not AND\"."] =
            "OUT ist nur dann 1, wenn A und B beide 0 sind.\n\nNOR bedeutet „nicht ODER“, so wie NAND „nicht UND“ bedeutet.",
        ["OUT is 1 when A and B differ.\n\nXOR is the heart of binary addition."] =
            "OUT ist 1, wenn sich A und B unterscheiden.\n\nXOR ist das Herzstück der binären Addition.",
        ["OUT is 1 when A and B are the same.\n\nXNOR is the opposite of XOR: a one-bit equality check."] =
            "OUT ist 1, wenn A und B gleich sind.\n\nXNOR ist das Gegenteil von XOR: ein Gleichheitstest für ein Bit.",
        ["Add two 1-bit numbers. 1 + 1 = 10 in binary: SUM is the low bit, CARRY the high bit."] =
            "Addiere zwei 1-Bit-Zahlen. 1 + 1 = 10 im Binärsystem: SUM ist das niedrige Bit, CARRY das hohe Bit.",
        ["Add three bits: A + B + CIN. Chain these and you can add numbers of any width.\n\nHint: two half adders and one more gate."] =
            "Addiere drei Bits: A + B + CIN. Schaltest du mehrere davon hintereinander, kannst du Zahlen beliebiger Breite addieren.\n\nTipp: zwei Halbaddierer und ein weiteres Gatter.",
        ["A multiplexer routes data. When SEL is 0, OUT = A. When SEL is 1, OUT = B."] =
            "Ein Multiplexer leitet Daten weiter. Ist SEL 0, gilt OUT = A. Ist SEL 1, gilt OUT = B.",
        ["Add two 2-bit numbers (0 to 3). A0 and B0 are the low bits. The result S2 S1 S0 goes up to 6."] =
            "Addiere zwei 2-Bit-Zahlen (0 bis 3). A0 und B0 sind die niedrigen Bits. Das Ergebnis S2 S1 S0 geht bis 6.",
        ["EQ is 1 when the 3-bit numbers A and B are equal.\n\nTwo bits are equal when they are NOT different. Finish this and the contract board opens."] =
            "EQ ist 1, wenn die 3-Bit-Zahlen A und B gleich sind.\n\nZwei Bits sind gleich, wenn sie NICHT verschieden sind. Schließ diese Lektion ab, und die Auftragstafel öffnet sich.",
        ["Q starts at 0. On every tick where T is 1, Q flips for the next tick. When T is 0 it keeps its value.\n\nHint: feed the REG's own output back into it, through a gate that flips it only when T is 1."] =
            "Q startet bei 0. Bei jedem Takt, in dem T 1 ist, kippt Q für den nächsten Takt. Ist T 0, behält Q seinen Wert.\n\nTipp: Führe den Ausgang des REG auf seinen eigenen Eingang zurück, über ein Gatter, das den Wert nur umkehrt, wenn T 1 ist.",
        ["A register that only listens when told to.\n\nOn a tick where LOAD is 1, store D. Otherwise keep the old value. Q shows what's stored.\n\nHint: a selector can choose between the old value and the new one."] =
            "Ein Register, das nur auf Befehl zuhört.\n\nIn einem Takt, in dem LOAD 1 ist, speichere D. Sonst behalte den alten Wert. Q zeigt, was gespeichert ist.\n\nTipp: Ein Umschalter kann zwischen dem alten und dem neuen Wert wählen.",
        ["Count clock ticks. Q1 Q0 is a 2-bit number that goes up by one on every tick where EN is 1, wrapping from 3 back to 0.\n\nHint: two REGs hold the count. Adding 1 is a job for a half adder."] =
            "Zähle Takte. Q1 Q0 ist eine 2-Bit-Zahl, die bei jedem Takt, in dem EN 1 ist, um eins steigt und von 3 wieder auf 0 springt.\n\nTipp: Zwei REGs halten den Zählerstand. 1 addieren ist ein Job für einen Halbaddierer.",

        // ---------- Sandbox ----------
        ["Free build with every chip you've unlocked. No tests: click inputs to toggle them and watch the signals flow."] =
            "Freies Bauen mit allen Chips, die du freigeschaltet hast. Keine Tests: Klick auf Eingänge, um sie umzuschalten, und sieh zu, wie die Signale fließen.",

        // ---------- Story contacts ----------
        ["Juno Reyes, founder"] = "Juno Reyes, Gründerin",

        // ---------- ByteMemory: memory chapters, contracts and parts ----------
        ["Parity check"] = "Paritätsprüfung",
        ["Amir Nouri, storage"] = "Amir Nouri, Speichersysteme",
        ["Every word in our memory is stored with a parity bit, so we can tell when a bit has flipped.\n\nWhen the word was written, P was set so that D0 to D3 and P together hold an even number of 1s. Raise ERROR when the word read back has an odd number of 1s."] =
            "Jedes Wort in unserem Speicher wird mit einem Paritätsbit abgelegt, damit wir merken, wenn ein Bit gekippt ist.\n\nBeim Schreiben wurde P so gesetzt, dass D0 bis D3 und P zusammen eine gerade Anzahl von Einsen enthalten. Melde ERROR, wenn das zurückgelesene Wort eine ungerade Anzahl von Einsen hat.",
        ["Memory map"] = "Speicherbelegung",
        ["Lea Fischer, board design"] = "Lea Fischer, Platinendesign",
        ["Our little computer has 16 addresses, A3 A2 A1 A0, and three chips that share them.\n\nAddresses 0 to 3 belong to the ROM, 4 to 11 to the RAM, and 12 to 15 to the input and output ports. Turn on the chip select (CS) of whichever chip owns the address, and only that one."] =
            "Unser kleiner Computer hat 16 Adressen, A3 A2 A1 A0, und drei Chips, die sie sich teilen.\n\nDie Adressen 0 bis 3 gehören dem ROM, 4 bis 11 dem RAM und 12 bis 15 den Ein- und Ausgabeports. Schalte die Chipauswahl (CS) des Chips ein, dem die Adresse gehört, und nur die.",
        ["Write protect"] = "Schreibschutz",
        ["The top half of our memory (A3 = 1) holds settings that must not be overwritten by accident.\n\nPass a write request WE through to WRITE, except when LOCK is on and the address is in the top half. Then block it and raise DENIED instead."] =
            "Die obere Hälfte unseres Speichers (A3 = 1) enthält Einstellungen, die nicht versehentlich überschrieben werden dürfen.\n\nLeite eine Schreibanfrage WE an WRITE weiter, außer wenn LOCK an ist und die Adresse in der oberen Hälfte liegt. Dann blockiere sie und melde stattdessen DENIED.",
        ["Buses"] = "Busse",
        ["From here on, numbers travel on buses: one thick wire carrying all 4 bits at once. Click a bus input to count it up, Ctrl + click to count down.\n\nSPLIT4 splits a bus into its four wires, B0 (worth 1) to B3 (worth 8). JOIN4 joins four wires into a bus. Both are free.\n\nDouble A: D = A × 2, wrapping past 15, and C is 1 when the doubled number needs a fifth bit.\n\nHint: doubling moves every bit one place up. You need no gates, only wires. A pin with nothing wired to it reads 0."] =
            "Ab jetzt reisen Zahlen auf Bussen: einer dicken Leitung, die alle 4 Bits auf einmal trägt. Klick auf einen Bus-Eingang, um hochzuzählen, mit Strg + Klick zählst du herunter.\n\nSPLIT4 teilt einen Bus in seine vier Leitungen auf, B0 (zählt 1) bis B3 (zählt 8). JOIN4 bündelt vier Leitungen zu einem Bus. Beide sind kostenlos.\n\nVerdopple A: D = A × 2, über 15 hinaus läuft es herum, und C ist 1, wenn die verdoppelte Zahl ein fünftes Bit braucht.\n\nTipp: Verdoppeln schiebt jedes Bit eine Stelle nach oben. Du brauchst keine Gatter, nur Leitungen. Ein Pin, an dem nichts hängt, liest 0.",
        ["Registers"] = "Register",
        ["A register holds a whole number. On a tick where LOAD is 1, store D. Otherwise keep what's there. Q shows the stored number.\n\nHint: it's four of the HOLD you built in the Memory chapter, side by side."] =
            "Ein Register hält eine ganze Zahl. In einem Takt, in dem LOAD 1 ist, speichere D. Sonst behalte den Wert. Q zeigt die gespeicherte Zahl.\n\nTipp: Das sind vier der HOLDs aus dem Speicher-Kapitel, nebeneinander.",
        ["A 4-bit switch: O follows A when SEL is 0, and B when SEL is 1."] = "Ein 4-Bit-Schalter: O folgt A, wenn SEL 0 ist, und B, wenn SEL 1 ist.",
        ["Memory: a 4-bit register. On a tick where LOAD is 1, stores D. Q shows what's stored."] =
            "Speicher: ein 4-Bit-Register. In einem Takt, in dem LOAD 1 ist, speichert es D. Q zeigt den gespeicherten Wert.",
        ["SR latch"] = "SR-Latch",
        ["Every circuit so far forgot everything the moment its inputs changed. On this board, a wire may loop back into its own chain, and a loop can hold a bit.\n\nS (set) turns Q on, R (reset) turns it off, and when both are 0, Q keeps whatever it was. S and R are never 1 together.\n\nHint: two NOR gates, each one's output wired into the other's input."] =
            "Jede Schaltung bisher hat alles vergessen, sobald sich ihre Eingänge geändert haben. Auf dieser Platine darf eine Leitung in ihre eigene Kette zurückführen, und eine Schleife kann ein Bit halten.\n\nS (setzen) schaltet Q ein, R (rücksetzen) schaltet es aus, und wenn beide 0 sind, behält Q seinen Wert. S und R sind nie gleichzeitig 1.\n\nTipp: zwei NOR-Gatter, der Ausgang von jedem in einen Eingang des anderen.",
        ["Latches"] = "Latches",
        ["D latch"] = "D-Latch",
        ["An SR latch needs two buttons. A D latch takes the bit to store on one wire, D, and an enable, EN.\n\nWhile EN is 1, Q follows D. While EN is 0, Q keeps the last value it had.\n\nHint: build an SR latch, then set it when D and EN are 1 and reset it when D is 0 and EN is 1."] =
            "Ein SR-Latch braucht zwei Knöpfe. Ein D-Latch bekommt das zu speichernde Bit auf einer Leitung, D, und eine Freigabe, EN.\n\nSolange EN 1 ist, folgt Q dem D. Solange EN 0 ist, behält Q seinen letzten Wert.\n\nTipp: Bau ein SR-Latch und setze es, wenn D und EN 1 sind, und setze es zurück, wenn D 0 und EN 1 ist.",
        ["Flip-flop"] = "Flipflop",
        ["This board runs on a clock. On every tick the logic settles and the outputs are read, then the clock pulses. The CLK part shows the clock: 0 while things settle, a short 1 on each tick.\n\nMake Q show what D was one tick ago.\n\nHint: two D latches in a row. The first is open while CLK is 0, the second while CLK is 1, so a bit can only move one step per tick. Finish this and the flip-flop becomes the REG part."] =
            "Diese Platine läuft mit einem Takt. In jedem Takt kommt die Logik zur Ruhe und die Ausgänge werden gelesen, dann pulsiert der Takt. Das Bauteil CLK zeigt den Takt: 0, solange alles zur Ruhe kommt, und in jedem Takt kurz 1.\n\nQ soll zeigen, was D einen Takt vorher war.\n\nTipp: zwei D-Latches hintereinander. Das erste ist offen, solange CLK 0 ist, das zweite, solange CLK 1 ist, also kann ein Bit pro Takt nur einen Schritt weiter. Schaffst du es, wird das Flipflop zum Bauteil REG.",
        ["A selector for whole numbers: when SEL is 0, O is A. When SEL is 1, it's B.\n\nMemory is full of choices like this: which register to read, which value to store.\n\nHint: split A and B, use one MUX per bit, all sharing the same SEL, and join the results into O."] =
            "Ein Wähler für ganze Zahlen: Wenn SEL 0 ist, ist O gleich A. Wenn SEL 1 ist, ist es B.\n\nSpeicher steckt voller solcher Entscheidungen: welches Register gelesen wird, welcher Wert gespeichert wird.\n\nTipp: Teile A und B auf, nimm einen MUX pro Bit, alle mit demselben SEL, und bündle die Ergebnisse zu O.",
        ["Two registers, R0 and R1, behind one set of pins. SEL picks which one you're talking to.\n\nQ always shows the register SEL picks. On a tick where WE (write enable) is 1, D is stored into that register, and the other one keeps its value. Both start at 0.\n\nHint: two REG4s and a MUX4. Each register's LOAD is WE, but only when SEL points at it."] =
            "Zwei Register, R0 und R1, hinter einem einzigen Satz Pins. SEL wählt, mit welchem du sprichst.\n\nQ zeigt immer das Register, das SEL wählt. In einem Takt, in dem WE (Schreibfreigabe) 1 ist, wird D in dieses Register gespeichert, und das andere behält seinen Wert. Beide starten bei 0.\n\nTipp: zwei REG4 und ein MUX4. Das LOAD jedes Registers ist WE, aber nur, wenn SEL auf es zeigt.",
        ["Memory keeps its words at addresses: 0, 1, 2, 3 and so on. To write one word, exactly one of them has to listen.\n\nA decoder turns a 2-bit address A1 A0 into four select lines: the line Y numbered by the address is 1, the others 0. When EN is 0, all four stay 0.\n\nHint: Y3 is A1 AND A0 AND EN. The others need some of the address bits flipped."] =
            "Speicher legt seine Wörter unter Adressen ab: 0, 1, 2, 3 und so weiter. Um ein Wort zu schreiben, muss genau eines davon zuhören.\n\nEin Decoder macht aus einer 2-Bit-Adresse A1 A0 vier Auswahlleitungen: Die Leitung Y mit der Nummer der Adresse ist 1, die anderen 0. Wenn EN 0 ist, bleiben alle vier 0.\n\nTipp: Y3 ist A1 AND A0 AND EN. Bei den anderen müssen einige Adressbits umgedreht werden.",
        ["Addresses"] = "Adressen",
        ["Memory cell"] = "Speicherzelle",
        ["A memory cell is one bit that sits on shared wires with lots of others, so it only reacts when it's picked.\n\nOn a tick where SEL and WE are both 1, store D. Q shows the stored bit while SEL is 1, and 0 otherwise, so the outputs of many cells can be joined with OR gates.\n\nHint: a HOLD for the bit, and an AND gate on the way out."] =
            "Eine Speicherzelle ist ein Bit, das sich die Leitungen mit vielen anderen teilt, deshalb reagiert sie nur, wenn sie ausgewählt ist.\n\nIn einem Takt, in dem SEL und WE beide 1 sind, speichere D. Q zeigt das gespeicherte Bit, solange SEL 1 ist, sonst 0, damit sich die Ausgänge vieler Zellen mit OR-Gattern zusammenführen lassen.\n\nTipp: ein HOLD für das Bit und ein AND-Gatter auf dem Weg nach draußen.",
        ["Random-access memory: four words of 4 bits, any of which you can read or write by its address A1 A0.\n\nQ always shows the word at the address. On a tick where WE is 1, D is written there. Every word starts at 0.\n\nHint: four REG4s hold the words. A decoder picks which one gets LOAD (with WE as its enable), and MUX4s pick which word comes out. Finish this and you get RAM16x4: the same thing with 16 words."] =
            "Arbeitsspeicher mit wahlfreiem Zugriff: vier Wörter zu 4 Bit, von denen du jedes über seine Adresse A1 A0 lesen oder schreiben kannst.\n\nQ zeigt immer das Wort an der Adresse. In einem Takt, in dem WE 1 ist, wird D dorthin geschrieben. Jedes Wort startet bei 0.\n\nTipp: Vier REG4 halten die Wörter. Ein Decoder wählt, welches LOAD bekommt (mit WE als Freigabe), und MUX4 wählen, welches Wort herauskommt. Schaffst du es, bekommst du RAM16x4: dasselbe mit 16 Wörtern.",
        ["Read-only memory holds words that never change: start-up code, fonts, tables. You set its contents when you build the board.\n\nQ is digit number A of π: 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5, 8, 9, 7, 9, 3 for A = 0 to 15.\n\nHint: you could work out every bit with gates, or place a ROM16x4, double-click it and type the 16 digits."] =
            "Festwertspeicher hält Wörter, die sich nie ändern: Startcode, Schriften, Tabellen. Seinen Inhalt legst du fest, wenn du die Platine baust.\n\nQ ist die Ziffer Nummer A von π: 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5, 8, 9, 7, 9, 3 für A = 0 bis 15.\n\nTipp: Du könntest jedes Bit mit Gattern ausrechnen, oder du setzt ein ROM16x4, doppelklickst es und tippst die 16 Ziffern ein.",
        ["Structures"] = "Strukturen",
        ["Stack"] = "Stack",
        ["A stack is a pile of words: you can only add to the top or take from the top. The last one in is the first one out.\n\nPUSH puts D on top. POP takes the top word off, so the one under it shows again. TOP shows the word on top. The stack holds 4 words; a word pushed off the bottom is lost, and popping an empty stack gives 0. If PUSH and POP come together, PUSH wins.\n\nHint: four REG4s in a row. On a push, every word moves one place down; on a pop, one place up. A MUX4 in front of each register picks which neighbour it copies."] =
            "Ein Stack ist ein Stapel von Wörtern: Du kannst nur oben etwas drauflegen oder oben etwas wegnehmen. Was zuletzt hineinkommt, kommt zuerst wieder heraus.\n\nPUSH legt D oben drauf. POP nimmt das oberste Wort weg, sodass das darunter wieder sichtbar wird. TOP zeigt das oberste Wort. Der Stack hält 4 Wörter; ein Wort, das unten herausgeschoben wird, ist verloren, und POP auf einem leeren Stack ergibt 0. Kommen PUSH und POP zusammen, gewinnt PUSH.\n\nTipp: vier REG4 in einer Reihe. Bei PUSH rückt jedes Wort einen Platz nach unten, bei POP einen nach oben. Ein MUX4 vor jedem Register wählt, welchen Nachbarn es übernimmt.",
        ["Queue"] = "Warteschlange",
        ["A queue is a line: words leave in the order they came in, first in, first out.\n\nPUSH adds D at the back. POP removes the word at the front. FRONT shows the word at the front. It holds up to 4 words, and PUSH and POP may come together.\n\nHint: keep the words in four registers, and two counters as pointers: one says where the next word goes, the other where the front is. A decoder and the write pointer pick the register to fill; MUX4s and the read pointer pick FRONT."] =
            "Eine Warteschlange ist eine Schlange: Wörter verlassen sie in der Reihenfolge, in der sie gekommen sind. Wer zuerst kommt, geht zuerst.\n\nPUSH stellt D hinten an. POP entfernt das Wort vorne. FRONT zeigt das Wort vorne. Sie hält bis zu 4 Wörter, und PUSH und POP dürfen zusammen kommen.\n\nTipp: Halte die Wörter in vier Registern und nimm zwei Zähler als Zeiger: Einer sagt, wohin das nächste Wort kommt, der andere, wo vorne ist. Ein Decoder und der Schreibzeiger wählen das Register, das gefüllt wird; MUX4 und der Lesezeiger wählen FRONT.",
        ["Cache"] = "Cache",
        ["Big memory is slow, so chips keep a small, fast copy of what they used last: a cache. Before reading the slow memory, they ask the cache whether it already has the address.\n\nThis cache remembers one address. On a tick where FILL is 1, it stores A. HIT is 1 when A is the address it holds. At the start it holds nothing, so there is no hit, not even for address 0.\n\nHint: a REG4 for the address, a HOLD that remembers that something was stored, and a 4-bit equality check."] =
            "Großer Speicher ist langsam, deshalb halten Chips eine kleine, schnelle Kopie dessen, was sie zuletzt benutzt haben: einen Cache. Bevor sie den langsamen Speicher lesen, fragen sie den Cache, ob er die Adresse schon hat.\n\nDieser Cache merkt sich eine Adresse. In einem Takt, in dem FILL 1 ist, speichert er A. HIT ist 1, wenn A die Adresse ist, die er hält. Am Anfang hält er nichts, also gibt es keinen Treffer, nicht einmal für Adresse 0.\n\nTipp: ein REG4 für die Adresse, ein HOLD, das sich merkt, dass etwas gespeichert wurde, und ein 4-Bit-Gleichheitstest.",
        ["Missed-call lamp"] = "Verpasster-Besuch-Lampe",
        ["Our smart doorbell should tell people someone rang while they were out.\n\nWhen the bell RINGs, light the LAMP straight away and keep it lit, even after the ringing stops, until the owner presses SEEN. If both happen at once, SEEN wins."] =
            "Unsere smarte Türklingel soll den Leuten zeigen, dass jemand geklingelt hat, während sie weg waren.\n\nWenn es klingelt (RING), schalte die Lampe (LAMP) sofort ein und lass sie an, auch wenn das Klingeln aufhört, bis der Besitzer SEEN drückt. Passiert beides gleichzeitig, gewinnt SEEN.",
        ["Alarm panel"] = "Alarmanlage",
        ["A home alarm panel.\n\nPressing ARM arms the system and DISARM disarms it, right away; if both are pressed together, DISARM wins. ARMED shows whether it's armed. Sound the SIREN whenever the DOOR is open while the system is armed."] =
            "Eine Alarmanlage fürs Haus.\n\nARM schaltet die Anlage scharf und DISARM schaltet sie unscharf, und zwar sofort; werden beide zusammen gedrückt, gewinnt DISARM. ARMED zeigt, ob sie scharf ist. Lass die Sirene (SIREN) heulen, wann immer die Tür (DOOR) offen ist, während die Anlage scharf ist.",
        ["Noor Haddad, installer"] = "Noor Haddad, Installation",
        ["Push-button lamp"] = "Tasterlampe",
        ["One button for our table lamp: press to turn it on, press again to turn it off.\n\nHolding the button down counts as one press. On the tick the button goes from released to PRESSed, the LAMP switches over from the next tick on. The lamp starts off."] =
            "Ein Knopf für unsere Tischlampe: einmal drücken zum Einschalten, noch mal drücken zum Ausschalten.\n\nGedrückt halten zählt als ein Druck. In dem Takt, in dem der Knopf von losgelassen auf gedrückt (PRESS) wechselt, schaltet die Lampe (LAMP) ab dem nächsten Takt um. Die Lampe ist anfangs aus.",
        ["Ada Okafor, product"] = "Ada Okafor, Produkt",
        ["Doorbell chime"] = "Türgong",
        ["Holding the doorbell button rings it over and over. We only want one chime per press.\n\nSend a PULSE on the tick the button goes from released to PRESSed, and only on that tick."] =
            "Wer den Klingelknopf gedrückt hält, lässt es immer wieder klingeln. Wir wollen nur einen Gong pro Druck.\n\nSende einen PULSE in dem Takt, in dem der Knopf von losgelassen auf gedrückt (PRESS) wechselt, und nur in diesem Takt.",
        ["Flipper debouncer"] = "Flipper-Entpreller",
        ["Our flipper buttons chatter: one press flickers on and off for a moment before it settles.\n\nOnly pass a press through when it's real: OUT is 1 on a tick where IN is 1 and was also 1 on the two ticks before."] =
            "Unsere Flipperknöpfe prellen: Ein Druck flackert kurz an und aus, bevor er sich beruhigt.\n\nLass einen Druck nur durch, wenn er echt ist: OUT ist 1 in einem Takt, in dem IN 1 ist und auch in den zwei Takten davor 1 war.",
        ["Instant replay"] = "Sofort-Wiederholung",
        ["The stadium screen shows the speed of the last pitch and the one before.\n\nVAL is the reading on each tick. LAST shows what VAL was one tick ago, BEFORE what it was two ticks ago. Both start at 0."] =
            "Die Stadionanzeige zeigt die Geschwindigkeit des letzten Wurfs und die des vorletzten.\n\nVAL ist der Messwert in jedem Takt. LAST zeigt, was VAL einen Takt vorher war, BEFORE, was es zwei Takte vorher war. Beide starten bei 0.",
        ["Tomas Reiter, scoreboards"] = "Tomas Reiter, Anzeigetafeln",
        ["Knock lock"] = "Klopfschloss",
        ["A secret knock opens the shed: knock, pause, knock, knock.\n\nEach tick, KNOCK says whether there was a knock. OPEN on a tick where the last four ticks, this one included, went 1, 0, 1, 1 (oldest first)."] =
            "Ein geheimes Klopfzeichen öffnet den Schuppen: klopf, Pause, klopf, klopf.\n\nIn jedem Takt sagt KNOCK, ob geklopft wurde. Öffne (OPEN) in einem Takt, in dem die letzten vier Takte, dieser mitgezählt, 1, 0, 1, 1 waren (der älteste zuerst).",
        ["Lift call lamps"] = "Aufzug-Ruflampen",
        ["Every floor has a call button with a lamp in it.\n\nPressing CALL on a floor lights that floor's LAMP from the next tick on, and it stays lit until the lift arrives there (AT). The lamp goes out from the tick after the lift arrives. If someone calls on the floor where the lift is arriving, the lamp stays out."] =
            "Jedes Stockwerk hat einen Rufknopf mit einer Lampe darin.\n\nEin Druck auf CALL in einem Stockwerk schaltet ab dem nächsten Takt dessen Lampe (LAMP) ein, und sie bleibt an, bis der Aufzug dort ankommt (AT). Ab dem Takt nach der Ankunft ist die Lampe aus. Ruft jemand in dem Stockwerk, in dem der Aufzug gerade ankommt, bleibt die Lampe aus.",
        ["Ruth Mbeki, controls"] = "Ruth Mbeki, Steuerung",
        ["Car park sign"] = "Parkhausanzeige",
        ["Our smallest car park has 3 spaces and a sign at the gate.\n\nCount the cars: ENTER adds one and LEAVE takes one away. The count can't go above 3 or below 0, and if both happen on the same tick it stays the same. Light FULL at 3 cars and EMPTY at 0. The count starts at 0."] =
            "Unser kleinstes Parkhaus hat 3 Plätze und eine Anzeige an der Schranke.\n\nZähle die Autos: ENTER zählt eins dazu und LEAVE eins ab. Der Zähler kann nicht über 3 oder unter 0 gehen, und passiert beides im selben Takt, bleibt er gleich. Lass bei 3 Autos FULL leuchten und bei 0 EMPTY. Der Zähler startet bei 0.",
        ["Jonas Berg, operations"] = "Jonas Berg, Betrieb",
        ["Code lock"] = "Codeschloss",
        ["A lock with a code the owner can change.\n\nOn a tick where SET is 1, store KEY as the new code. OPEN on a tick where ENTER is 1 and KEY matches the stored code. The code starts as 0."] =
            "Ein Schloss mit einem Code, den der Besitzer ändern kann.\n\nIn einem Takt, in dem SET 1 ist, speichere KEY als neuen Code. Öffne (OPEN) in einem Takt, in dem ENTER 1 ist und KEY zum gespeicherten Code passt. Der Code ist anfangs 0.",
        ["Each table keeps the best score of the day.\n\nWhen a game ends, DONE is 1 and SCORE holds its score. If it beats the best so far, it becomes the new best from the next tick. BEST shows the best score, and starts at 0."] =
            "Jeder Tisch merkt sich die beste Punktzahl des Tages.\n\nWenn ein Spiel endet, ist DONE 1 und SCORE hält seine Punktzahl. Schlägt sie die bisher beste, wird sie ab dem nächsten Takt die neue beste. BEST zeigt die beste Punktzahl und startet bei 0.",
        ["Sold-out lights"] = "Ausverkauft-Lampen",
        ["Our machines have four slots, numbered 0 to 3 by A1 A0.\n\nWhen the last item in a slot sells, SOLD comes with that slot's number: mark it empty from the next tick on. EMPTY shows the mark of the slot A1 A0 points at. REFILL clears every mark, and wins if it comes with SOLD."] =
            "Unsere Automaten haben vier Fächer, nummeriert von 0 bis 3 durch A1 A0.\n\nWenn das letzte Stück in einem Fach verkauft ist, kommt SOLD mit der Nummer dieses Fachs: Markiere es ab dem nächsten Takt als leer. EMPTY zeigt die Markierung des Fachs, auf das A1 A0 zeigt. REFILL löscht alle Markierungen und gewinnt, wenn es mit SOLD zusammen kommt.",
        ["Radio presets"] = "Radio-Senderspeicher",
        ["Four preset buttons for our car radio.\n\nP1 P0 is the preset button that's held. TUNE shows the station saved on it. Holding it while STORE is 1 saves FREQ there. Every preset starts at 0."] =
            "Vier Stationstasten für unser Autoradio.\n\nP1 P0 ist die Taste, die gedrückt ist. TUNE zeigt den Sender, der darauf gespeichert ist. Wird sie gedrückt, während STORE 1 ist, wird FREQ dort gespeichert. Jede Taste startet bei 0.",
        ["Mei Lin, car audio"] = "Mei Lin, Autoradios",
        ["Lap time log"] = "Rundenzeit-Protokoll",
        ["The track logs every lap time for the coaches.\n\nOn a tick where LOG is 1, LAP is written at the next free place in the log: place 0, then 1, 2 and so on, back to 0 after 15. On other ticks, Q shows the time at place READ. While logging, Q shows what was at the place being written, before the new time goes in.\n\nHint: one RAM16x4. A counter makes the write address, and a MUX4 picks the address the RAM sees."] =
            "Die Rennbahn protokolliert jede Rundenzeit für die Trainer.\n\nIn einem Takt, in dem LOG 1 ist, wird LAP an den nächsten freien Platz im Protokoll geschrieben: Platz 0, dann 1, 2 und so weiter, nach 15 wieder 0. In anderen Takten zeigt Q die Zeit an Platz READ. Während protokolliert wird, zeigt Q, was an dem Platz stand, der gerade beschrieben wird, bevor die neue Zeit hineinkommt.\n\nTipp: ein RAM16x4. Ein Zähler liefert die Schreibadresse, und ein MUX4 wählt die Adresse, die das RAM sieht.",
        ["Carla Ruiz, timing"] = "Carla Ruiz, Zeitmessung",
        ["Calendar chip"] = "Kalenderchip",
        ["Our watch needs to know how long each month is.\n\nMONTH is 1 for January up to 12 for December. EXTRA is how many days the month has beyond 28: 3 for January, 0 for February (we skip leap years), 3 for March, 2 for April, and so on. For 0, 13, 14 and 15, EXTRA is 0."] =
            "Unsere Uhr muss wissen, wie lang jeder Monat ist.\n\nMONTH ist 1 für Januar bis 12 für Dezember. EXTRA ist, wie viele Tage der Monat über 28 hinaus hat: 3 für Januar, 0 für Februar (Schaltjahre lassen wir weg), 3 für März, 2 für April und so weiter. Für 0, 13, 14 und 15 ist EXTRA 0.",
        ["Otto Lang, watchmaker"] = "Otto Lang, Uhrmacher",
        ["Undo history"] = "Rückgängig-Verlauf",
        ["Our drawing app needs an undo button for its brush size.\n\nSAVE remembers VAL on top of the history. UNDO goes back one step. OUT shows the last value remembered, and CAN_UNDO is 1 while there's anything to undo. The history keeps the last 4 values; older ones are forgotten. If SAVE and UNDO come together, SAVE wins."] =
            "Unsere Mal-App braucht einen Rückgängig-Knopf für die Pinselgröße.\n\nSAVE merkt sich VAL oben im Verlauf. UNDO geht einen Schritt zurück. OUT zeigt den zuletzt gemerkten Wert, und CAN_UNDO ist 1, solange es etwas rückgängig zu machen gibt. Der Verlauf hält die letzten 4 Werte; ältere werden vergessen. Kommen SAVE und UNDO zusammen, gewinnt SAVE.",
        ["Hana Sato, apps"] = "Hana Sato, Apps",
        ["Bump flags"] = "Stoßmelder",
        ["Remember us? Bitsy, our parcel robot, now drives through busy offices, and customers want to know when it bumps into things.\n\nWhen the left bumper is HIT, light WARN_L straight away and keep it lit until someone presses RESET. Same for the right side. RESET clears both and wins if it comes together with a hit."] =
            "Erinnerst du dich an uns? Bitsy, unser Paketroboter, fährt jetzt durch volle Büros, und die Kunden wollen wissen, wenn er irgendwo anstößt.\n\nWird die linke Stoßstange getroffen (HIT), schalte WARN_L sofort ein und lass es an, bis jemand RESET drückt. Genauso für die rechte Seite. RESET löscht beide und gewinnt, wenn es mit einem Treffer zusammen kommt.",
        ["Bump log"] = "Stoßprotokoll",
        ["The service team wants the last few seconds before a bump.\n\nEvery tick, shift HIT into LOG: the newest reading becomes bit 0, the reading before it bit 1, and so on, up to 4 readings. LOG shows the readings up to the last tick, so this tick's HIT appears on the next one. It starts at 0."] =
            "Das Serviceteam will die letzten Sekunden vor einem Stoß sehen.\n\nSchiebe in jedem Takt HIT in LOG: Der neueste Messwert wird Bit 0, der davor Bit 1 und so weiter, bis zu 4 Messwerte. LOG zeigt die Messwerte bis zum letzten Takt, das HIT dieses Takts erscheint also im nächsten. Es startet bei 0.",
        ["Route memory"] = "Routenspeicher",
        ["Customers want Bitsy to learn new routes by being shown once.\n\nA route has 16 steps, numbered by STEP. While Bitsy is being shown the way, REC is 1 and TURN is the direction to take at that step: store it. When it drives on its own, DIR shows the direction stored for STEP. Every step starts at 0."] =
            "Die Kunden wollen, dass Bitsy neue Routen lernt, wenn man sie ihm einmal zeigt.\n\nEine Route hat 16 Schritte, nummeriert durch STEP. Während Bitsy der Weg gezeigt wird, ist REC 1 und TURN ist die Richtung für diesen Schritt: Speichere sie. Fährt er allein, zeigt DIR die für STEP gespeicherte Richtung. Jeder Schritt startet bei 0.",
        ["Parcel queue"] = "Paket-Warteschlange",
        ["Bitsy 3 goes into production next month, and it carries up to 3 parcels at once.\n\nLOAD puts a parcel in, with ROOM saying where it goes. DROP delivers the parcel that's been on board longest. NEXT shows the room of that parcel, or 0 when Bitsy is EMPTY. LOAD and DROP may come together."] =
            "Bitsy 3 geht nächsten Monat in Serie und trägt bis zu 3 Pakete auf einmal.\n\nLOAD lädt ein Paket ein, und ROOM sagt, wohin es geht. DROP liefert das Paket aus, das am längsten an Bord ist. NEXT zeigt den Raum dieses Pakets oder 0, wenn Bitsy leer ist (EMPTY). LOAD und DROP dürfen zusammen kommen.",
        ["Quad latch"] = "Vierfach-Latch",
        ["Theo and I make memory chips in my grandmother's wine cellar. Our first product needs a design: four latches in one package.\n\nWhile EN is 1, Q follows D. While EN is 0, Q holds the last number it had. Q starts at 0."] =
            "Theo und ich bauen Speicherchips im Weinkeller meiner Großmutter. Unser erstes Produkt braucht einen Entwurf: vier Latches in einem Gehäuse.\n\nSolange EN 1 ist, folgt Q dem D. Solange EN 0 ist, hält Q die letzte Zahl, die es hatte. Q startet bei 0.",
        ["Ines Varga, co-founder"] = "Ines Varga, Mitgründerin",
        ["Register chip"] = "Registerchip",
        ["The quad latch sold out at the electronics fair. Customers now ask for a clocked register.\n\nOn a tick where LOAD is 1, store D. On a tick where CLR is 1, clear it to 0 instead; CLR wins over LOAD. Q shows the stored number."] =
            "Das Vierfach-Latch war auf der Elektronikmesse ausverkauft. Jetzt fragen die Kunden nach einem getakteten Register.\n\nIn einem Takt, in dem LOAD 1 ist, speichere D. In einem Takt, in dem CLR 1 ist, lösche es stattdessen auf 0; CLR gewinnt gegen LOAD. Q zeigt die gespeicherte Zahl.",
        ["Bank select"] = "Bankauswahl",
        ["Our boards will carry four memory banks, and the address picks the bank.\n\nThe top two bits of A (A3 and A2) say which bank: turn on that bank's chip select CS, and only while EN is 1. The low two bits don't matter here."] =
            "Unsere Platinen bekommen vier Speicherbänke, und die Adresse wählt die Bank.\n\nDie oberen zwei Bits von A (A3 und A2) sagen, welche Bank: Schalte die Chipauswahl CS dieser Bank ein, und nur, solange EN 1 ist. Die unteren zwei Bits spielen hier keine Rolle.",
        ["SRAM bank"] = "SRAM-Bank",
        ["Our first memory bank: 16 words of 4 bits.\n\nQ shows the word at address A, but only while OE (output enable) is 1; otherwise Q is 0, so several banks can share the wires. On a tick where WE is 1, D is written to address A, whatever OE is."] =
            "Unsere erste Speicherbank: 16 Wörter zu 4 Bit.\n\nQ zeigt das Wort an Adresse A, aber nur, solange OE (Ausgabefreigabe) 1 ist; sonst ist Q 0, damit sich mehrere Bänke die Leitungen teilen können. In einem Takt, in dem WE 1 ist, wird D an Adresse A geschrieben, egal was OE ist.",
        ["Boot ROM"] = "Boot-ROM",
        ["A computer maker wants our banks, but their board needs a boot ROM that plays its start-up code, one word per tick.\n\nThe code is 1 B A D B 0 0 2 C 0 F F E E 4 2 (16 hex words). CODE shows word 0 at the start. On every tick where RUN is 1, move on to the next word, and wrap back to word 0 after word 15.\n\nHint: a 4-bit counter for the address and a ROM16x4 for the code."] =
            "Ein Computerhersteller will unsere Bänke, aber seine Platine braucht ein Boot-ROM, das den Startcode abspielt, ein Wort pro Takt.\n\nDer Code ist 1 B A D B 0 0 2 C 0 F F E E 4 2 (16 Hex-Wörter). CODE zeigt am Anfang Wort 0. In jedem Takt, in dem RUN 1 ist, geht es zum nächsten Wort, und nach Wort 15 wieder zurück zu Wort 0.\n\nTipp: ein 4-Bit-Zähler für die Adresse und ein ROM16x4 für den Code.",
        ["Calculator stack"] = "Taschenrechner-Stack",
        ["A pocket calculator maker needs a stack chip. Their calculators work on the top two numbers of the stack.\n\nPUSH puts D on top; POP takes the top number off. X shows the top number and Y the one under it. The stack holds 4 numbers, popping an empty stack gives 0, and PUSH wins over POP."] =
            "Ein Hersteller von Taschenrechnern braucht einen Stack-Chip. Seine Rechner arbeiten mit den obersten zwei Zahlen des Stacks.\n\nPUSH legt D oben drauf; POP nimmt die oberste Zahl weg. X zeigt die oberste Zahl und Y die darunter. Der Stack hält 4 Zahlen, POP auf einem leeren Stack ergibt 0, und PUSH gewinnt gegen POP.",
        ["Cache module"] = "Cache-Modul",
        ["The big one: a cache that makes our memory fast enough for real computers. If this works, it goes into production.\n\nThe cache has two lines. A0 picks the line, and the other three bits, A3 A2 A1, are the tag. On a tick where FILL is 1, the line A0 picks stores the tag and the word D. HIT is 1 when that line holds something and its tag matches A's. Q shows the stored word on a hit, and 0 otherwise. Both lines start empty."] =
            "Der große Moment: ein Cache, der unseren Speicher schnell genug für echte Computer macht. Wenn das funktioniert, geht er in Serie.\n\nDer Cache hat zwei Zeilen. A0 wählt die Zeile, und die anderen drei Bits, A3 A2 A1, sind das Tag. In einem Takt, in dem FILL 1 ist, speichert die Zeile, die A0 wählt, das Tag und das Wort D. HIT ist 1, wenn diese Zeile etwas hält und ihr Tag zu dem von A passt. Q zeigt bei einem Treffer das gespeicherte Wort, sonst 0. Beide Zeilen starten leer.",
        ["Address decoder: the output Y numbered by A1 A0 is 1, the other three are 0. With EN at 0, all four are 0."] =
            "Adressdecoder: Der Ausgang Y mit der Nummer A1 A0 ist 1, die anderen drei sind 0. Ist EN 0, sind alle vier 0.",
        ["Memory: 16 addresses of 4 bits each. Q always shows what's stored at address A. On a tick where WE is 1, D is written to address A."] =
            "Speicher: 16 Adressen zu je 4 Bit. Q zeigt immer, was an Adresse A gespeichert ist. In einem Takt, in dem WE 1 ist, wird D an Adresse A geschrieben.",
        ["Read-only memory: 16 addresses of 4 bits each, set on the board. Q shows what's stored at address A. Double-click it to edit its contents."] =
            "Festwertspeicher: 16 Adressen zu je 4 Bit, festgelegt auf der Platine. Q zeigt, was an Adresse A gespeichert ist. Doppelklick zum Bearbeiten des Inhalts.",
    };
}
