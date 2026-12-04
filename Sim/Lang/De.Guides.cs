namespace ByteMemory.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Guides = new()
    {
        // ---- Lesson guides: not ----
        ["One gate to start from"] = "Ein Gatter als Anfang",
        ["Everything in a computer is built from tiny switches called gates. Every wire carries one bit: 0 (off) or 1 (on)."] =
            "Alles in einem Computer besteht aus winzigen Schaltern, den Gattern. Jede Leitung trägt ein Bit: 0 (aus) oder 1 (an).",
        ["You start with a single gate, NAND. Its output is 0 only when both of its inputs are 1. In every other case it outputs 1."] =
            "Du beginnst mit einem einzigen Gatter, NAND. Sein Ausgang ist nur dann 0, wenn beide Eingänge 1 sind. In allen anderen Fällen gibt es 1 aus.",
        ["A NOT gate (an inverter) flips a bit: 0 becomes 1 and 1 becomes 0. Look at the NAND table: when both inputs are the same, the output is the opposite of them."] =
            "Ein NOT-Gatter (ein Inverter) dreht ein Bit um: Aus 0 wird 1 und aus 1 wird 0. Schau dir die NAND-Tabelle an: Wenn beide Eingänge gleich sind, ist der Ausgang das Gegenteil davon.",
        ["Drag from one pin to another to draw a wire. One output can feed as many inputs as you like."] =
            "Zieh von einem Pin zu einem anderen, um eine Leitung zu legen. Ein Ausgang kann beliebig viele Eingänge versorgen.",
        ["Click an input terminal on the left to flip it between 0 and 1, and watch the signals light up."] =
            "Klick links auf einen Eingangsanschluss, um ihn zwischen 0 und 1 umzuschalten, und sieh zu, wie die Signale aufleuchten.",
        ["Feed the same signal into both of the NAND's inputs."] =
            "Führ dasselbe Signal in beide Eingänge des NAND.",
        ["A NAND gets A = 1 and B = 1. What does it output?"] = "Ein NAND bekommt A = 1 und B = 1. Was gibt es aus?",
        ["NAND outputs 0 only when both inputs are 1, and that's this case."] =
            "NAND gibt nur dann 0 aus, wenn beide Eingänge 1 sind – und genau das ist hier der Fall.",
        ["You wire A into both inputs of a NAND. What comes out when A is 0?"] =
            "Du verbindest A mit beiden Eingängen eines NAND. Was kommt heraus, wenn A 0 ist?",
        ["NAND(0, 0) = 1. So 0 in gives 1 out, and 1 in gives 0 out: that's a NOT."] =
            "NAND(0, 0) = 1. Aus 0 wird also 1 und aus 1 wird 0: Das ist ein NOT.",

        // ---- and ----
        ["Undoing the NOT in NAND"] = "Das NOT in NAND rückgängig machen",
        ["AND outputs 1 only when A and B are both 1. It's how a circuit says \"this AND that must be true\"."] =
            "AND gibt nur dann 1 aus, wenn A und B beide 1 sind. So sagt eine Schaltung „dies UND das muss wahr sein“.",
        ["NAND literally means NOT-AND: it's an AND with its answer flipped. Flip the answer back and you have AND."] =
            "NAND heißt wörtlich NOT-AND: ein AND mit umgedrehter Antwort. Dreh die Antwort zurück, und du hast AND.",
        ["NOT is in your parts bar now: it's the circuit you just built, packed into one part."] =
            "NOT ist jetzt in deiner Bauteilleiste: Es ist die Schaltung, die du gerade gebaut hast, verpackt in ein Bauteil.",
        ["Two parts are enough."] = "Zwei Bauteile reichen.",
        ["Want a challenge? Use nothing but NAND gates in every lesson for the Madness achievement."] =
            "Lust auf eine Herausforderung? Nutze in jeder Lektion nur NAND-Gatter, um den Erfolg „Wahnsinn“ zu bekommen.",
        ["A NAND outputs 0. What are its inputs?"] = "Ein NAND gibt 0 aus. Wie sind seine Eingänge?",
        ["Both 0"] = "Beide 0",
        ["Exactly one of them is 1"] = "Genau einer ist 1",
        ["Both 1"] = "Beide 1",
        ["NAND only outputs 0 when both inputs are 1."] = "NAND gibt nur 0 aus, wenn beide Eingänge 1 sind.",
        ["What do you get when you put a NOT after a NAND?"] = "Was erhältst du, wenn du ein NOT hinter ein NAND setzt?",
        ["NAND again"] = "Wieder NAND",
        ["NAND is AND flipped. Flipping it again gives AND back."] =
            "NAND ist ein umgedrehtes AND. Dreht man es noch einmal um, erhält man wieder AND.",

        // ---- or ----
        ["At least one"] = "Mindestens einer",
        ["OR outputs 1 when A is 1, when B is 1, or when both are. It's 0 only when both inputs are 0."] =
            "OR gibt 1 aus, wenn A 1 ist, wenn B 1 ist oder wenn beide 1 sind. Es ist nur 0, wenn beide Eingänge 0 sind.",
        ["A handy trick called De Morgan's law: \"A or B\" is the same as \"not (not A and not B)\". In words: the output is 0 only when A is 0 and B is 0."] =
            "Ein praktischer Trick, das De-Morgan-Gesetz: „A oder B“ ist dasselbe wie „nicht (nicht A und nicht B)“. In Worten: Der Ausgang ist nur 0, wenn A 0 und B 0 ist.",
        ["A NAND already gives you \"not (... and ...)\". So you only need to flip the inputs before they go into a NAND."] =
            "Ein NAND liefert dir schon „nicht (… und …)“. Du musst also nur die Eingänge umdrehen, bevor sie in ein NAND gehen.",
        ["Put a NOT on each input, then feed both into one NAND."] =
            "Setz ein NOT an jeden Eingang und führ dann beide in ein NAND.",
        ["Check all four input combinations with the switches before you run the tests."] =
            "Prüf alle vier Eingangskombinationen mit den Schaltern, bevor du die Tests startest.",
        ["A = 0 and B = 1. What does OR output?"] = "A = 0 und B = 1. Was gibt OR aus?",
        ["OR needs only one of its inputs to be 1."] = "Bei OR muss nur einer der Eingänge 1 sein.",
        ["Which of these is the same as A OR B?"] = "Welcher dieser Ausdrücke ist dasselbe wie A OR B?",
        ["The NAND of the flipped inputs is 0 only when both flipped inputs are 1, which means A and B were both 0. That's exactly OR."] =
            "Das NAND der umgedrehten Eingänge ist nur 0, wenn beide umgedrehten Eingänge 1 sind – also wenn A und B beide 0 waren. Das ist genau OR.",

        // ---- nor ----
        ["Not OR"] = "Nicht OR",
        ["NOR is OR with its answer flipped: it outputs 1 only when both inputs are 0."] =
            "NOR ist OR mit umgedrehter Antwort: Es gibt nur 1 aus, wenn beide Eingänge 0 sind.",
        ["Like NAND, NOR is a universal gate: you could build a whole computer from NORs alone. The computer that guided the Apollo missions to the Moon was built almost entirely from NOR gates."] =
            "Wie NAND ist NOR ein universelles Gatter: Du könntest einen ganzen Computer nur aus NORs bauen. Der Computer, der die Apollo-Missionen zum Mond steuerte, bestand fast nur aus NOR-Gattern.",
        ["You have OR and NOT now. What's the quickest way to flip OR's answer?"] =
            "Du hast jetzt OR und NOT. Wie drehst du die Antwort von OR am schnellsten um?",
        ["From NANDs only it takes four gates: three for the OR and one more to flip it."] =
            "Nur aus NANDs braucht es vier Gatter: drei für das OR und eins, um es umzudrehen.",
        ["A = 1 and B = 0. What does NOR output?"] = "A = 1 und B = 0. Was gibt NOR aus?",
        ["Any 1 on the inputs makes OR give 1, so NOR gives 0."] =
            "Jede 1 an den Eingängen lässt OR 1 ausgeben, also gibt NOR 0 aus.",
        ["For how many of the four input combinations does NOR output 1?"] =
            "Bei wie vielen der vier Eingangskombinationen gibt NOR 1 aus?",
        ["One"] = "Eine",
        ["Two"] = "Zwei",
        ["Three"] = "Drei",
        ["Only for A = 0, B = 0."] = "Nur bei A = 0, B = 0.",

        // ---- xor ----
        ["Different or the same?"] = "Verschieden oder gleich?",
        ["XOR (exclusive OR) outputs 1 when A and B are different, and 0 when they're the same."] =
            "XOR (exklusives OR) gibt 1 aus, wenn A und B verschieden sind, und 0, wenn sie gleich sind.",
        ["It's OR without the \"both\" case: (A OR B) AND NOT (A AND B)."] =
            "Es ist OR ohne den Fall „beide“: (A OR B) AND NOT (A AND B).",
        ["XOR is at the heart of adding numbers. In binary 1 + 1 = 10, so the low bit of a sum is 0 when both bits are 1: exactly XOR."] =
            "XOR ist das Herzstück beim Addieren. Binär ist 1 + 1 = 10, also ist das niedrige Bit einer Summe 0, wenn beide Bits 1 sind: genau XOR.",
        ["One way: feed A and B into an OR and into a NAND, then AND the two results together."] =
            "Ein Weg: Führ A und B in ein OR und in ein NAND und verknüpf dann beide Ergebnisse mit AND.",
        ["From NANDs only it takes just four gates: share the first NAND's output with two of the others."] =
            "Nur aus NANDs braucht es bloß vier Gatter: Teil den Ausgang des ersten NAND mit zwei der anderen.",
        ["A = 1 and B = 1. What does XOR output?"] = "A = 1 und B = 1. Was gibt XOR aus?",
        ["The inputs are the same, so XOR gives 0."] = "Die Eingänge sind gleich, also gibt XOR 0 aus.",
        ["Which of these is A XOR B?"] = "Welcher dieser Ausdrücke ist A XOR B?",
        ["OR says at least one is 1, NAND says they're not both 1. Together: exactly one is 1."] =
            "OR sagt: Mindestens einer ist 1. NAND sagt: Nicht beide sind 1. Zusammen: Genau einer ist 1.",

        // ---- xnor ----
        ["An equality check"] = "Eine Gleichheitsprüfung",
        ["XNOR is XOR flipped: it outputs 1 when A and B are the same."] =
            "XNOR ist ein umgedrehtes XOR: Es gibt 1 aus, wenn A und B gleich sind.",
        ["That makes it a comparator for single bits: XNOR answers \"are these two bits equal?\". You'll need that for EQ3 soon."] =
            "Damit ist es ein Vergleicher für einzelne Bits: XNOR beantwortet „Sind diese beiden Bits gleich?“. Das brauchst du bald für EQ3.",
        ["You have XOR and NOT."] = "Du hast XOR und NOT.",
        ["From NANDs only: the four-NAND XOR, plus one more NAND used as a NOT."] =
            "Nur aus NANDs: das XOR aus vier NANDs plus ein weiteres NAND als NOT.",
        ["A = 0 and B = 0. What does XNOR output?"] = "A = 0 und B = 0. Was gibt XNOR aus?",
        ["Both are 0, so they're equal and XNOR gives 1."] = "Beide sind 0, also gleich, und XNOR gibt 1 aus.",
        ["XNOR(A, B) is 1. What do you know?"] = "XNOR(A, B) ist 1. Was weißt du?",
        ["A and B are both 1"] = "A und B sind beide 1",
        ["A and B are equal"] = "A und B sind gleich",
        ["A and B are different"] = "A und B sind verschieden",
        ["XNOR is 1 for 0, 0 and for 1, 1: whenever the bits match."] =
            "XNOR ist 1 bei 0, 0 und bei 1, 1: immer dann, wenn die Bits übereinstimmen.",

        // ---- half ----
        ["Adding two bits"] = "Zwei Bits addieren",
        ["Binary has only two digits, 0 and 1, but adding works just like on paper: 0 + 0 = 0, 0 + 1 = 1, and 1 + 1 = 10 (that's 2 in binary)."] =
            "Binär gibt es nur zwei Ziffern, 0 und 1, aber Addieren funktioniert genau wie auf Papier: 0 + 0 = 0, 0 + 1 = 1 und 1 + 1 = 10 (das ist 2 in binär).",
        ["So adding two bits gives a two-bit answer. The low bit is SUM. The high bit is CARRY: the 1 you carry into the next column."] =
            "Zwei Bits zu addieren ergibt also eine zweistellige Antwort. Das niedrige Bit ist SUM. Das hohe Bit ist CARRY: der Übertrag, die 1, die du in die nächste Spalte mitnimmst.",
        ["Look at the table: SUM is 1 when exactly one input is 1. CARRY is 1 only when both are."] =
            "Schau dir die Tabelle an: SUM ist 1, wenn genau ein Eingang 1 ist. CARRY ist nur 1, wenn beide es sind.",
        ["This chip has two outputs, and each one gets its own gate."] =
            "Dieser Chip hat zwei Ausgänge, und jeder bekommt sein eigenes Gatter.",
        ["SUM behaves like a gate you already know. So does CARRY."] =
            "SUM verhält sich wie ein Gatter, das du schon kennst. CARRY ebenfalls.",
        ["What is 1 + 1 in binary?"] = "Was ist 1 + 1 in binär?",
        ["Binary 10 means one 2 and no 1s. So SUM is 0 and CARRY is 1."] =
            "Binär 10 bedeutet eine 2 und keine 1. Also ist SUM 0 und CARRY 1.",
        ["Which gate gives a half adder's CARRY?"] = "Welches Gatter liefert das CARRY eines Halbaddierers?",
        ["CARRY is 1 only when both bits are 1: that's AND."] = "CARRY ist nur 1, wenn beide Bits 1 sind: Das ist AND.",

        // ---- full ----
        ["Carrying the one"] = "Die Eins im Übertrag",
        ["When you add numbers with more than one bit, every column has to add three bits: A, B and the carry coming in from the column on its right (CIN)."] =
            "Wenn du Zahlen mit mehr als einem Bit addierst, muss jede Spalte drei Bits addieren: A, B und den Übertrag aus der Spalte rechts daneben (CIN).",
        ["The result is still at most 3, so two output bits are enough: SUM, the low bit, and COUT, the carry out to the next column."] =
            "Das Ergebnis ist höchstens 3, also reichen zwei Ausgangsbits: SUM, das niedrige Bit, und COUT, der Übertrag in die nächste Spalte.",
        ["Chain full adders, each COUT into the next one's CIN, and you can add numbers of any width. That's called a ripple-carry adder."] =
            "Häng Volladdierer hintereinander, jedes COUT in das CIN des nächsten, und du kannst Zahlen beliebiger Breite addieren. Das nennt man Ripple-Carry-Addierer.",
        ["First add A and B with one half adder. Then add CIN to that sum with a second half adder."] =
            "Addier zuerst A und B mit einem Halbaddierer. Dann addier CIN mit einem zweiten Halbaddierer zu dieser Summe.",
        ["There's a carry out if either half adder carried. They can never both carry, so one OR joins them."] =
            "Es gibt einen Übertrag, wenn einer der Halbaddierer einen hatte. Beide können nie gleichzeitig einen haben, also verbindet ein OR sie.",
        ["A = 1, B = 1 and CIN = 1. What are SUM and COUT?"] = "A = 1, B = 1 und CIN = 1. Was sind SUM und COUT?",
        ["SUM 1, COUT 1"] = "SUM 1, COUT 1",
        ["SUM 0, COUT 1"] = "SUM 0, COUT 1",
        ["SUM 1, COUT 0"] = "SUM 1, COUT 0",
        ["1 + 1 + 1 = 3, which is 11 in binary."] = "1 + 1 + 1 = 3, und das ist 11 in binär.",
        ["In a chain of full adders, where does COUT go?"] = "Wohin geht COUT in einer Kette von Volladdierern?",
        ["Into the next column's CIN"] = "In das CIN der nächsten Spalte",
        ["Back into its own A"] = "Zurück in sein eigenes A",
        ["Into its own SUM"] = "In sein eigenes SUM",
        ["The carry moves one column to the left, just like on paper."] =
            "Der Übertrag wandert eine Spalte nach links, genau wie auf Papier.",

        // ---- mux ----
        ["A switch for signals"] = "Eine Weiche für Signale",
        ["A multiplexer (MUX) picks one of two inputs and passes it through. SEL is the selector: SEL = 0 lets A through, SEL = 1 lets B through."] =
            "Ein Multiplexer (MUX) wählt einen von zwei Eingängen und lässt ihn durch. SEL ist der Wähler: SEL = 0 lässt A durch, SEL = 1 lässt B durch.",
        ["Processors are full of them: a MUX chooses which value goes into a register, which result an instruction returns, which colour a pixel gets."] =
            "Prozessoren sind voll davon: Ein MUX entscheidet, welcher Wert in ein Register kommt, welches Ergebnis ein Befehl liefert, welche Farbe ein Pixel bekommt.",
        ["Think of it as two gates that each let their input through only when it's chosen, and an OR that merges what comes out."] =
            "Stell es dir als zwei Gatter vor, die ihren Eingang nur durchlassen, wenn er gewählt ist, und ein OR, das zusammenführt, was herauskommt.",
        ["A AND (NOT SEL) is A when SEL is 0, and 0 otherwise."] = "A AND (NOT SEL) ist A, wenn SEL 0 ist, und sonst 0.",
        ["B AND SEL is B when SEL is 1, and 0 otherwise."] = "B AND SEL ist B, wenn SEL 1 ist, und sonst 0.",
        ["OR the two together."] = "Verknüpf die beiden mit OR.",
        ["SEL = 1, A = 0 and B = 1. What does OUT show?"] = "SEL = 1, A = 0 und B = 1. Was zeigt OUT?",
        ["SEL = 1 picks B, and B is 1."] = "SEL = 1 wählt B, und B ist 1.",
        ["What does A AND (NOT SEL) give when SEL is 1?"] = "Was ergibt A AND (NOT SEL), wenn SEL 1 ist?",
        ["Always 0"] = "Immer 0",
        ["NOT SEL is 0, and anything AND 0 is 0. That blocks A whenever B is chosen."] =
            "NOT SEL ist 0, und alles AND 0 ist 0. Das sperrt A, sobald B gewählt ist.",

        // ---- add2 ----
        ["Adding real numbers"] = "Echte Zahlen addieren",
        ["Two bits hold a number from 0 to 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 and B0 are the low bits (worth 1), A1 and B1 the high bits (worth 2)."] =
            "Zwei Bits fassen eine Zahl von 0 bis 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 und B0 sind die niedrigen Bits (Wert 1), A1 und B1 die hohen Bits (Wert 2).",
        ["Add column by column, just like on paper: the low column first, then the high column plus any carry. The last carry becomes S2."] =
            "Addier Spalte für Spalte, genau wie auf Papier: zuerst die niedrige Spalte, dann die hohe Spalte plus einen etwaigen Übertrag. Der letzte Übertrag wird zu S2.",
        ["The biggest possible sum is 3 + 3 = 6, which is 110 in binary."] =
            "Die größtmögliche Summe ist 3 + 3 = 6, und das ist 110 in binär.",
        ["Nothing carries into the low column, so a half adder is enough there."] =
            "In die niedrige Spalte kommt kein Übertrag, dort reicht also ein Halbaddierer.",
        ["The high column adds A1, B1 and the low column's carry: a job for a full adder."] =
            "Die hohe Spalte addiert A1, B1 und den Übertrag der niedrigen Spalte: ein Job für einen Volladdierer.",
        ["The high column's COUT is S2."] = "Das COUT der hohen Spalte ist S2.",
        ["What is 2 + 3 as a three-bit binary number?"] = "Was ist 2 + 3 als dreistellige Binärzahl?",
        ["2 + 3 = 5 = 4 + 1, which is 101."] = "2 + 3 = 5 = 4 + 1, also 101.",
        ["The low column carries a 1. Where does it go?"] = "Die niedrige Spalte hat einen Übertrag von 1. Wohin geht er?",
        ["Into the high column's CIN"] = "In das CIN der hohen Spalte",
        ["Straight to S2"] = "Direkt zu S2",
        ["Nowhere, it's dropped"] = "Nirgendwohin, er verfällt",
        ["It's added into the next column, just like carrying on paper."] =
            "Er wird in die nächste Spalte addiert, genau wie der Übertrag auf Papier.",

        // ---- eq3 ----
        ["Comparing numbers"] = "Zahlen vergleichen",
        ["Two numbers are equal when every one of their bits matches: A0 with B0, A1 with B1 and A2 with B2."] =
            "Zwei Zahlen sind gleich, wenn jedes ihrer Bits übereinstimmt: A0 mit B0, A1 mit B1 und A2 mit B2.",
        ["You already have a one-bit equality check: XNOR. Check each pair of bits, then make sure all three checks say yes."] =
            "Du hast schon eine Gleichheitsprüfung für ein Bit: XNOR. Prüf jedes Bitpaar und sorg dann dafür, dass alle drei Prüfungen Ja sagen.",
        ["Three XNORs, one per pair of bits."] = "Drei XNORs, eins pro Bitpaar.",
        ["Two ANDs combine three results: (x AND y) AND z."] = "Zwei ANDs verknüpfen drei Ergebnisse: (x AND y) AND z.",
        ["Watch the wiring: A0 pairs with B0, not with A1."] = "Achte auf die Verdrahtung: A0 gehört zu B0, nicht zu A1.",
        ["A = 101 and B = 100. Which bit is different?"] = "A = 101 und B = 100. Welches Bit ist verschieden?",
        ["Bit 0 (the lowest)"] = "Bit 0 (das niedrigste)",
        ["Bit 1"] = "Bit 1",
        ["Bit 2"] = "Bit 2",
        ["The rightmost bits are 1 and 0. The other two pairs match."] =
            "Die Bits ganz rechts sind 1 und 0. Die anderen beiden Paare stimmen überein.",
        ["Which gate tells you whether two bits are equal?"] = "Welches Gatter sagt dir, ob zwei Bits gleich sind?",
        ["XNOR is 1 when the bits match."] = "XNOR ist 1, wenn die Bits übereinstimmen.",

        // ---- m-delay ----
        ["Q shows what D was one tick ago."] = "Q zeigt, was D vor einem Takt war.",

        // ---- m-toggle ----
        ["Feedback"] = "Rückkopplung",
        ["A wire may loop from a REG's output back into the logic that feeds its own input. That's feedback: the next value can depend on the current one."] =
            "Eine Leitung darf vom Ausgang eines REG zurück in die Logik führen, die seinen eigenen Eingang speist. Das ist Rückkopplung: Der nächste Wert kann vom aktuellen abhängen.",
        ["TOGGLE flips its stored bit on every tick where T is 1, and keeps it when T is 0."] =
            "TOGGLE dreht sein gespeichertes Bit in jedem Takt um, in dem T 1 ist, und behält es, wenn T 0 ist.",
        ["Ask yourself: given the current value Q and the input T, what should the next value be?"] =
            "Frag dich: Was soll bei aktuellem Wert Q und Eingang T der nächste Wert sein?",
        ["The next Q is Q when T is 0, and NOT Q when T is 1."] = "Das nächste Q ist Q, wenn T 0 ist, und NOT Q, wenn T 1 ist.",
        ["That's a gate you know: Q XOR T."] = "Das ist ein Gatter, das du kennst: Q XOR T.",
        ["Wire the REG's own q output back into that gate."] = "Führ den eigenen q-Ausgang des REG zurück in dieses Gatter.",
        ["Q is 1 and T is 1. What is Q after the tick?"] = "Q ist 1 und T ist 1. Was ist Q nach dem Takt?",
        ["T = 1 flips it."] = "T = 1 dreht es um.",
        ["Which gate flips a bit only when its other input is 1?"] = "Welches Gatter dreht ein Bit nur um, wenn sein anderer Eingang 1 ist?",
        ["X XOR 0 = X, and X XOR 1 = NOT X."] = "X XOR 0 = X und X XOR 1 = NOT X.",

        // ---- m-hold ----
        ["Load or keep"] = "Laden oder behalten",
        ["Real registers don't take a new value on every tick. They have a LOAD (or enable) signal: only when it's 1 do they store something new."] =
            "Echte Register übernehmen nicht in jedem Takt einen neuen Wert. Sie haben ein LOAD-Signal (oder Enable): Nur wenn es 1 ist, speichern sie etwas Neues.",
        ["When LOAD is 0 the register has to keep its value, which means feeding its own output back into itself."] =
            "Wenn LOAD 0 ist, muss das Register seinen Wert behalten – also seinen eigenen Ausgang in sich zurückführen.",
        ["So on every tick there's a choice between two values: the new D or the old Q. Choosing between two values is something you've already built."] =
            "In jedem Takt gibt es also eine Wahl zwischen zwei Werten: dem neuen D oder dem alten Q. Etwas, das zwischen zwei Werten wählt, hast du schon gebaut.",
        ["A MUX with LOAD on its SEL input."] = "Ein MUX mit LOAD an seinem SEL-Eingang.",
        ["When LOAD is 0, pass the REG's own Q. When it's 1, pass D."] =
            "Wenn LOAD 0 ist, lass das eigene Q des REG durch. Wenn es 1 ist, lass D durch.",
        ["Mind the MUX's pin order: A is picked when SEL is 0."] = "Achte auf die Pin-Reihenfolge des MUX: A wird gewählt, wenn SEL 0 ist.",
        ["LOAD = 0, D = 1, and the stored value is 0. What's stored after the tick?"] =
            "LOAD = 0, D = 1, und der gespeicherte Wert ist 0. Was ist nach dem Takt gespeichert?",
        ["LOAD is 0, so it keeps the 0."] = "LOAD ist 0, also behält es die 0.",
        ["What goes into the MUX's A input (picked when SEL is 0)?"] = "Was kommt in den Eingang A des MUX (gewählt, wenn SEL 0 ist)?",
        ["The REG's own Q"] = "Das eigene Q des REG",
        ["When LOAD is 0 the register keeps its value, so its own output is fed back in."] =
            "Wenn LOAD 0 ist, behält das Register seinen Wert, also wird sein eigener Ausgang zurückgeführt.",

        // ---- m-count ----
        ["Counting ticks"] = "Takte zählen",
        ["A counter is a register that adds 1 to itself. With two bits it counts 0, 1, 2, 3 and then wraps back to 0."] =
            "Ein Zähler ist ein Register, das 1 zu sich selbst addiert. Mit zwei Bits zählt er 0, 1, 2, 3 und springt dann zurück auf 0.",
        ["On each tick the next value is the current value plus EN: 1 while counting, 0 while paused. Adding one bit to a number is what a half adder does."] =
            "In jedem Takt ist der nächste Wert der aktuelle Wert plus EN: 1 beim Zählen, 0 in der Pause. Ein Bit zu einer Zahl addieren – genau das macht ein Halbaddierer.",
        ["Q0 flips on every counted tick. Q1 flips only when Q0 rolls over from 1 back to 0."] =
            "Q0 wechselt bei jedem gezählten Takt. Q1 wechselt nur, wenn Q0 von 1 zurück auf 0 springt.",
        ["Two REGs: one for Q0 and one for Q1."] = "Zwei REGs: eins für Q0 und eins für Q1.",
        ["One half adder for bit 0: Q0 + EN. Its SUM is the next Q0, and its CARRY moves on to bit 1."] =
            "Ein Halbaddierer für Bit 0: Q0 + EN. Sein SUM ist das nächste Q0, und sein CARRY geht weiter an Bit 1.",
        ["A second half adder for bit 1: Q1 + that carry. Its own carry is dropped, and that's the wrap-around."] =
            "Ein zweiter Halbaddierer für Bit 1: Q1 + dieser Übertrag. Sein eigener Übertrag verfällt – das ist der Überlauf zurück auf 0.",
        ["The count is 3 (Q1 = 1, Q0 = 1) and EN = 1. What is it after the tick?"] =
            "Der Zählerstand ist 3 (Q1 = 1, Q0 = 1) und EN = 1. Was ist er nach dem Takt?",
        ["Two bits can't hold 4, so the count wraps around to 0."] = "Zwei Bits können keine 4 fassen, also springt der Zähler auf 0 zurück.",
        ["When does Q1 change?"] = "Wann ändert sich Q1?",
        ["On every tick"] = "In jedem Takt",
        ["When Q0 and EN are both 1"] = "Wenn Q0 und EN beide 1 sind",
        ["When EN is 0"] = "Wenn EN 0 ist",
        ["That's exactly when bit 0 carries."] = "Genau dann hat Bit 0 einen Übertrag.",

        // ---- Career ----
        ["Apprentice"] = "Lehrling",
        ["Technician"] = "Techniker",
        ["Engineer"] = "Ingenieur",
        ["Senior engineer"] = "Senior-Ingenieur",
        ["Chip architect"] = "Chiparchitekt",
        ["Finish the previous lesson first."] = "Schließ zuerst die vorige Lektion ab.",
        ["Finish the tutorial to open the contract board."] = "Schließ das Tutorial ab, um die Auftragstafel zu öffnen.",
        ["Requires the rank {0}."] = "Erfordert den Rang {0}.",
        ["Finish first: {0}."] = "Erst abschließen: {0}.",
        ["Not on offer right now."] = "Derzeit nicht im Angebot.",

        // ---- Blueprints ----
        ["Your own chip, as you built it in the workshop."] = "Dein eigener Chip, so wie du ihn in der Werkstatt gebaut hast.",
        ["NAND is where everything starts. Every other part is built from NAND gates, so there's nothing smaller inside."] =
            "Mit NAND fängt alles an. Jedes andere Bauteil besteht aus NAND-Gattern, also steckt nichts Kleineres darin.",
        ["CLK is the clock itself: it reads 0 while the logic settles, then pulses to 1 on every tick."] =
            "CLK ist der Takt selbst: Er steht auf 0, während sich die Logik stabilisiert, und springt dann in jedem Takt kurz auf 1.",
        ["You build {0} yourself in the {1} lesson. Finish it and you can look inside here."] =
            "Du baust {0} selbst in der Lektion „{1}“. Schließ sie ab, dann kannst du hier hineinschauen.",
        ["You build {0} yourself in the {1} contract. Finish it and you can look inside here."] =
            "Du baust {0} selbst im Auftrag „{1}“. Schließ ihn ab, dann kannst du hier hineinschauen.",
        ["Your build from the {0} lesson."] = "Dein Aufbau aus der Lektion „{0}“.",
        ["Your build from the {0} contract."] = "Dein Aufbau aus dem Auftrag „{0}“.",
        ["{0} came from the {1} lesson, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus der Lektion „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} came from the {1} contract, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus dem Auftrag „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} is a basic part with nothing to look inside."] = "{0} ist ein Grundbauteil, in das man nicht hineinschauen kann.",
        ["REG is a basic part, but this is how you could build one from 9 NANDs and the clock: two latches in a row, a master-slave flip-flop."] =
            "REG ist ein Grundbauteil, aber so könntest du eins aus 9 NANDs und dem Takt bauen: zwei Latches hintereinander, ein Master-Slave-Flipflop.",

        // ---- Lock reasons ----
        ["Finish the basics first."] = "Schließ zuerst die Grundlagen ab.",
        ["This is the last lesson of the basics. Finish it and the contract board opens: real clients who pay up front."] =
            "Das ist die letzte Lektion der Grundlagen. Schaffst du sie, öffnet sich die Auftragstafel: echte Kunden, die im Voraus zahlen.",

        // ---------- ByteMemory: guides for the memory chapters ----------
        ["Register file"] = "Registersatz",
        ["Decoder"] = "Decoder",
        ["High-score keeper"] = "Highscore-Wächter",
        ["Numbers on buses"] = "Zahlen auf Bussen",
        ["A bus is a bundle of wires drawn as one thick trace. It carries a whole number, and the board shows its value. Bus pins are drawn as tall pads and connect only to buses of the same width."] =
            "Ein Bus ist ein Bündel von Leitungen, gezeichnet als eine dicke Leiterbahn. Er trägt eine ganze Zahl, und die Platine zeigt ihren Wert. Bus-Pins sind hohe Pads und verbinden sich nur mit Bussen derselben Breite.",
        ["When you need the bits themselves, SPLIT4 unbundles a bus into its four wires, and JOIN4 bundles four wires back into a bus."] =
            "Wenn du die einzelnen Bits brauchst, teilt SPLIT4 einen Bus in seine vier Leitungen auf, und JOIN4 bündelt vier Leitungen wieder zu einem Bus.",
        ["Bit 0 of A becomes bit 1 of D, bit 1 becomes bit 2, and so on. Bit 3 falls off the top: that's C."] =
            "Bit 0 von A wird Bit 1 von D, Bit 1 wird Bit 2 und so weiter. Bit 3 fällt oben heraus: Das ist C.",
        ["Nothing goes into bit 0 of D. An unwired pin reads 0, which is exactly what doubling needs."] =
            "In Bit 0 von D kommt nichts. Ein unverbundener Pin liest 0, und genau das braucht das Verdoppeln.",
        ["Click the A terminal to count it up and watch D: 1, 2, 3 become 2, 4, 6."] =
            "Klick auf den Anschluss A, um hochzuzählen, und beobachte D: Aus 1, 2, 3 wird 2, 4, 6.",
        ["A = 6 (0110). What is D?"] = "A = 6 (0110). Was ist D?",
        ["Every bit moves up one place: 0110 becomes 1100 = 12."] = "Jedes Bit rückt eine Stelle nach oben: Aus 0110 wird 1100 = 12.",
        ["Which part turns a 4-bit bus into four separate wires?"] = "Welches Bauteil macht aus einem 4-Bit-Bus vier einzelne Leitungen?",
        ["SPLIT4 splits a bus apart; JOIN4 does the opposite."] = "SPLIT4 teilt einen Bus auf; JOIN4 macht das Gegenteil.",
        ["A whole number that stays"] = "Eine ganze Zahl, die bleibt",
        ["Like HOLD, a register only takes a new value when told to. Otherwise it keeps what it has, tick after tick."] =
            "Wie HOLD übernimmt ein Register nur dann einen neuen Wert, wenn es dazu aufgefordert wird. Sonst behält es seinen Wert, Takt für Takt.",
        ["Four HOLDs side by side, all listening to the same LOAD."] = "Vier HOLDs nebeneinander, die alle auf dasselbe LOAD hören.",
        ["Run the clock with Step and watch Q change only on ticks where LOAD is 1."] =
            "Lass den Takt mit Schritt laufen und sieh zu, wie sich Q nur in Takten ändert, in denen LOAD 1 ist.",
        ["Q is 9. On the next tick LOAD = 0 and D = 4. What is Q after the tick?"] =
            "Q ist 9. Im nächsten Takt sind LOAD = 0 und D = 4. Was ist Q nach dem Takt?",
        ["With LOAD at 0, the register keeps its value."] = "Mit LOAD auf 0 behält das Register seinen Wert.",
        ["How many bits of memory does REG4 hold?"] = "Wie viele Bits Speicher hat REG4?",
        ["One bit per memory cell, four cells."] = "Ein Bit pro Speicherzelle, vier Zellen.",
        ["Choosing a whole number"] = "Eine ganze Zahl auswählen",
        ["All four share the same SEL, so the whole number switches at once."] =
            "Alle vier teilen sich dasselbe SEL, damit die ganze Zahl auf einmal umschaltet.",
        ["MUX picks A when SEL is 0 and B when SEL is 1. Use one per bit."] = "MUX nimmt A, wenn SEL 0 ist, und B, wenn SEL 1 ist. Nimm einen pro Bit.",
        ["Wire SEL to all four MUXes. Ctrl + drop keeps the wire for more pins."] =
            "Verbinde SEL mit allen vier MUX. Mit Strg beim Loslassen behältst du die Leitung für weitere Pins.",
        ["SEL = 1, A = 3, B = 12. What is O?"] = "SEL = 1, A = 3, B = 12. Was ist O?",
        ["SEL = 1 picks B."] = "SEL = 1 wählt B.",
        ["How many MUX parts does an 8-bit selector need?"] = "Wie viele MUX braucht ein 8-Bit-Wähler?",
        ["One for each bit."] = "Einen für jedes Bit.",
        ["A loop that remembers"] = "Eine Schleife, die sich erinnert",
        ["Wire a gate's output back into its own chain and the signal chases its own tail. Usually that's a mistake, but done right, a loop settles into one of two stable states and stays there. That's memory."] =
            "Verbinde den Ausgang eines Gatters zurück in seine eigene Kette, und das Signal jagt seinem eigenen Schwanz hinterher. Meistens ist das ein Fehler, aber richtig gemacht, kommt eine Schleife in einem von zwei stabilen Zuständen zur Ruhe und bleibt dort. Das ist Speicher.",
        ["Take two NOR gates and wire each one's output into the other's input. If Q is 1, the other NOR sees a 1 and outputs 0, which keeps Q at 1. If Q is 0, it all holds the other way round. Either state holds itself."] =
            "Nimm zwei NOR-Gatter und verbinde den Ausgang von jedem mit einem Eingang des anderen. Ist Q 1, sieht das andere NOR eine 1 und gibt 0 aus, und das hält Q auf 1. Ist Q 0, hält sich alles andersherum. Jeder der beiden Zustände hält sich selbst.",
        ["The free inputs push it over: a 1 on S forces the loop to Q = 1, a 1 on R forces it to Q = 0. When both go back to 0, the loop keeps whatever it was pushed to."] =
            "Die freien Eingänge kippen sie um: Eine 1 an S zwingt die Schleife zu Q = 1, eine 1 an R zu Q = 0. Gehen beide zurück auf 0, behält die Schleife den Zustand, in den sie gekippt wurde.",
        ["R goes into the NOR whose output is Q; S goes into the other one."] = "R geht in das NOR, dessen Ausgang Q ist; S geht in das andere.",
        ["The board runs tick by tick so you can see Q hold on to its value. Flip S, then flip it back."] =
            "Die Platine läuft Takt für Takt, damit du siehst, wie Q seinen Wert festhält. Schalte S um und dann wieder zurück.",
        ["This is the only lesson where a loop through plain gates is the answer, not a bug."] =
            "Das ist die einzige Lektion, in der eine Schleife durch einfache Gatter die Lösung ist und kein Fehler.",
        ["S was 1 a moment ago and is now 0. R is 0. What is Q?"] = "S war gerade eben 1 und ist jetzt 0. R ist 0. Was ist Q?",
        ["S set the latch, and with both inputs at 0 it keeps that value."] = "S hat das Latch gesetzt, und mit beiden Eingängen auf 0 behält es diesen Wert.",
        ["What does a NOR output when one of its inputs is 1?"] = "Was gibt ein NOR aus, wenn einer seiner Eingänge 1 ist?",
        ["NOR is 1 only when both inputs are 0."] = "NOR ist nur dann 1, wenn beide Eingänge 0 sind.",
        ["It depends on the other input"] = "Das hängt vom anderen Eingang ab",
        ["Storing a bit on one wire"] = "Ein Bit über eine Leitung speichern",
        ["An SR latch needs a set button and a reset button. Most of the time you just want to say: store this bit, now."] =
            "Ein SR-Latch braucht einen Setz- und einen Rücksetzknopf. Meistens willst du aber einfach sagen: Speichere dieses Bit, jetzt.",
        ["A D latch does that. D is the bit, EN (enable) says when. While EN is 1 the latch is transparent: Q simply follows D. The moment EN drops to 0, Q freezes at whatever D was."] =
            "Das macht ein D-Latch. D ist das Bit, EN (Freigabe) sagt, wann. Solange EN 1 ist, ist das Latch durchsichtig: Q folgt einfach D. Sobald EN auf 0 fällt, friert Q bei dem Wert ein, den D gerade hatte.",
        ["Inside, it's an SR latch with a little logic in front: set when D is 1 and EN is 1, reset when D is 0 and EN is 1. With EN at 0, both S and R stay 0, so the latch holds."] =
            "Innen ist es ein SR-Latch mit etwas Logik davor: setzen, wenn D 1 und EN 1 ist, rücksetzen, wenn D 0 und EN 1 ist. Mit EN auf 0 bleiben S und R beide 0, also hält das Latch.",
        ["Rebuild the two-NOR latch from the last lesson behind those gates."] = "Bau das Latch aus zwei NORs aus der letzten Lektion hinter diese Gatter.",
        ["EN is 1 and D changes from 0 to 1. What does Q do?"] = "EN ist 1 und D wechselt von 0 auf 1. Was macht Q?",
        ["While EN is 1 the latch is transparent: Q follows D."] = "Solange EN 1 ist, ist das Latch durchsichtig: Q folgt D.",
        ["Stays 0"] = "Bleibt 0",
        ["Changes to 1 right away"] = "Wechselt sofort auf 1",
        ["Changes on the next tick"] = "Wechselt im nächsten Takt",
        ["EN is 0. What are S and R inside the latch?"] = "EN ist 0. Was sind S und R im Latch?",
        ["Both ANDs see EN = 0, so neither sets nor resets: the latch holds."] =
            "Beide ANDs sehen EN = 0, also wird weder gesetzt noch rückgesetzt: Das Latch hält.",
        ["One step per tick"] = "Ein Schritt pro Takt",
        ["A D latch follows D for as long as it's enabled. In a clocked circuit that's a problem: a value could race through several latches in a row within one tick."] =
            "Ein D-Latch folgt D, solange es freigegeben ist. In einer getakteten Schaltung ist das ein Problem: Ein Wert könnte in einem Takt durch mehrere Latches hintereinander rasen.",
        ["Clocked boards run in ticks. On each tick the logic settles, the outputs are read, and then the clock pulses. CLK shows that clock: 0 while things settle, then a short 1."] =
            "Getaktete Platinen laufen in Takten. In jedem Takt kommt die Logik zur Ruhe, die Ausgänge werden gelesen, und dann pulsiert der Takt. CLK zeigt diesen Takt: 0, solange alles zur Ruhe kommt, dann kurz 1.",
        ["A flip-flop is two D latches in a row. The first is open while CLK is 0 and takes in D. The second opens only while CLK is 1 and copies what the first holds. So a bit moves exactly one step per tick, and Q shows what D was one tick ago."] =
            "Ein Flipflop sind zwei D-Latches hintereinander. Das erste ist offen, solange CLK 0 ist, und nimmt D auf. Das zweite öffnet nur, solange CLK 1 ist, und kopiert, was das erste hält. So rückt ein Bit pro Takt genau einen Schritt weiter, und Q zeigt, was D einen Takt vorher war.",
        ["First latch: D in, enabled by NOT CLK. Second latch: the first latch's Q in, enabled by CLK."] =
            "Erstes Latch: D hinein, freigegeben durch NOT CLK. Zweites Latch: das Q des ersten hinein, freigegeben durch CLK.",
        ["Memory starts at 0, so Q is 0 on the very first tick."] = "Speicher startet bei 0, also ist Q im allerersten Takt 0.",
        ["Finish it and REG, the flip-flop as one part, is yours. Double-click a REG later to see a version built from 9 NANDs."] =
            "Schaffst du es, gehört REG dir, das Flipflop als ein Bauteil. Doppelklick später auf ein REG, um eine Version aus 9 NANDs zu sehen.",
        ["D was 1 on the last tick and is 0 now. What does the flip-flop show on Q right now?"] =
            "D war im letzten Takt 1 und ist jetzt 0. Was zeigt das Flipflop gerade auf Q?",
        ["Why two latches and not one?"] = "Warum zwei Latches und nicht eins?",
        ["The two latches are never open at the same time, so nothing can race through."] =
            "Die beiden Latches sind nie gleichzeitig offen, also kann nichts durchrasen.",
        ["So a bit moves only one step per tick"] = "Damit ein Bit pro Takt nur einen Schritt weiterrückt",
        ["To store two bits"] = "Um zwei Bits zu speichern",
        ["To make it faster"] = "Damit es schneller ist",
        ["One wire carries one bit. A 4-bit number needs four wires, and memory moves whole words around all the time, so wiring them one bit at a time gets tiring fast."] =
            "Eine Leitung trägt ein Bit. Eine 4-Bit-Zahl braucht vier Leitungen, und Speicher schiebt ständig ganze Wörter herum, also wird es schnell mühsam, sie Bit für Bit zu verdrahten.",
        ["A word of memory is a row of memory cells that hold one number together. That row is a register."] =
            "Ein Speicherwort ist eine Reihe von Speicherzellen, die zusammen eine Zahl halten. Diese Reihe ist ein Register.",
        ["Reading memory means choosing: which register's word goes out on the wires? Each choice is a selector, a MUX, and for 4-bit numbers you need four of them working together."] =
            "Speicher lesen heißt wählen: Wessen Wort geht auf die Leitungen hinaus? Jede Wahl ist ein Wähler, ein MUX, und für 4-Bit-Zahlen brauchst du vier davon, die zusammenarbeiten.",
        ["Two registers, one set of pins"] = "Zwei Register, ein Satz Pins",
        ["Real chips don't give every register its own pins: that would need far too many. Instead, registers share the same data wires, and a select signal says which one you mean."] =
            "Echte Chips geben nicht jedem Register eigene Pins: Das wären viel zu viele. Stattdessen teilen sich die Register dieselben Datenleitungen, und ein Auswahlsignal sagt, welches gemeint ist.",
        ["Reading: a selector picks which register's word reaches Q. Writing: the word on D goes to every register, but only the selected one gets LOAD."] =
            "Lesen: Ein Wähler entscheidet, wessen Wort bei Q ankommt. Schreiben: Das Wort auf D geht an jedes Register, aber nur das ausgewählte bekommt LOAD.",
        ["That's a register file, the smallest kind of addressable memory. SEL is its address."] =
            "Das ist ein Registersatz, die kleinste Art adressierbaren Speichers. SEL ist seine Adresse.",
        ["R0's LOAD is WE AND NOT SEL. R1's LOAD is WE AND SEL."] = "Das LOAD von R0 ist WE AND NOT SEL. Das LOAD von R1 ist WE AND SEL.",
        ["A MUX4 with SEL on its SEL input picks the word for Q."] = "Ein MUX4 mit SEL an seinem SEL-Eingang wählt das Wort für Q.",
        ["D can go straight to both registers: only the one that gets LOAD stores it."] =
            "D kann direkt an beide Register gehen: Nur das, das LOAD bekommt, speichert es.",
        ["SEL = 1 and WE = 1. Which register stores D?"] = "SEL = 1 und WE = 1. Welches Register speichert D?",
        ["SEL picks R1, and only the picked register gets LOAD."] = "SEL wählt R1, und nur das gewählte Register bekommt LOAD.",
        ["Both"] = "Beide",
        ["SEL = 0 and WE = 0. What does Q show?"] = "SEL = 0 und WE = 0. Was zeigt Q?",
        ["Q always shows the register SEL picks, writing or not."] = "Q zeigt immer das Register, das SEL wählt, ob geschrieben wird oder nicht.",
        ["What's in R0"] = "Was in R0 steht",
        ["What's in R1"] = "Was in R1 steht",
        ["One line per address"] = "Eine Leitung pro Adresse",
        ["Memory gives every word a number, its address. To write a word, the address has to wake up exactly one of them."] =
            "Speicher gibt jedem Wort eine Nummer, seine Adresse. Um ein Wort zu schreiben, muss die Adresse genau eines davon aufwecken.",
        ["A decoder does that: two address bits give four combinations, and each combination switches on its own output line. Address 2 (A1 = 1, A0 = 0) lights Y2 and nothing else."] =
            "Das macht ein Decoder: Zwei Adressbits ergeben vier Kombinationen, und jede Kombination schaltet ihre eigene Ausgangsleitung ein. Adresse 2 (A1 = 1, A0 = 0) lässt Y2 leuchten und sonst nichts.",
        ["EN (enable) switches the whole decoder off. That's how memory writes only when it's told to."] =
            "EN (Freigabe) schaltet den ganzen Decoder ab. So schreibt Speicher nur, wenn er dazu aufgefordert wird.",
        ["Each output is an AND of three things: EN and the two address bits, some of them flipped."] =
            "Jeder Ausgang ist ein AND aus drei Dingen: EN und den zwei Adressbits, einige davon umgedreht.",
        ["Y0 needs NOT A0 and NOT A1. Y3 needs A0 and A1."] = "Y0 braucht NOT A0 und NOT A1. Y3 braucht A0 und A1.",
        ["Two NOTs are enough for the whole decoder: share them."] = "Zwei NOTs reichen für den ganzen Decoder: Teile sie.",
        ["A1 = 0, A0 = 1, EN = 1. Which output is 1?"] = "A1 = 0, A0 = 1, EN = 1. Welcher Ausgang ist 1?",
        ["A1 A0 = 01 is address 1."] = "A1 A0 = 01 ist Adresse 1.",
        ["How many outputs does a decoder with 3 address bits need?"] = "Wie viele Ausgänge braucht ein Decoder mit 3 Adressbits?",
        ["3 bits give 2 × 2 × 2 = 8 addresses."] = "3 Bits ergeben 2 × 2 × 2 = 8 Adressen.",
        ["A bit on a shared wire"] = "Ein Bit auf einer geteilten Leitung",
        ["A real memory chip is a grid of cells, thousands of them on the same wires. Each cell has a select line from the decoder; only the selected cell reacts."] =
            "Ein echter Speicherchip ist ein Raster aus Zellen, Tausende davon an denselben Leitungen. Jede Zelle hat eine Auswahlleitung vom Decoder; nur die ausgewählte Zelle reagiert.",
        ["To store, a cell needs to be selected and told to write. To read, a selected cell puts its bit on the output, and every other cell puts out 0. Then the outputs of all the cells can simply be ORed together."] =
            "Zum Speichern muss eine Zelle ausgewählt sein und den Befehl zum Schreiben bekommen. Zum Lesen legt eine ausgewählte Zelle ihr Bit auf den Ausgang, und jede andere Zelle gibt 0 aus. Dann lassen sich die Ausgänge aller Zellen einfach mit OR verknüpfen.",
        ["HOLD stores D when its LOAD is 1. LOAD = SEL AND WE."] = "HOLD speichert D, wenn sein LOAD 1 ist. LOAD = SEL AND WE.",
        ["On the way out: Q = stored bit AND SEL."] = "Auf dem Weg nach draußen: Q = gespeichertes Bit AND SEL.",
        ["SEL = 0, WE = 1. Does the cell store D?"] = "SEL = 0, WE = 1. Speichert die Zelle D?",
        ["A cell that isn't selected ignores the write."] = "Eine Zelle, die nicht ausgewählt ist, ignoriert das Schreiben.",
        ["Yes"] = "Ja",
        ["No"] = "Nein",
        ["Why does an unselected cell output 0?"] = "Warum gibt eine nicht ausgewählte Zelle 0 aus?",
        ["Only the selected cell's bit gets through the OR."] = "Nur das Bit der ausgewählten Zelle kommt durch das OR.",
        ["To save power"] = "Um Strom zu sparen",
        ["So many cells can be ORed onto one wire"] = "Damit viele Zellen per OR auf eine Leitung können",
        ["It can't output anything else"] = "Sie kann nichts anderes ausgeben",
        ["Random-access memory"] = "Arbeitsspeicher",
        ["Put the last few lessons together and you have RAM: words in registers, a decoder to pick which one is written, and selectors to pick which one is read."] =
            "Setz die letzten Lektionen zusammen, und du hast RAM: Wörter in Registern, einen Decoder, der wählt, welches geschrieben wird, und Wähler, die wählen, welches gelesen wird.",
        ["Random access means you can reach any word in one step, just by its address, rather than waiting for it to come round."] =
            "Wahlfreier Zugriff heißt, dass du jedes Wort in einem Schritt erreichst, einfach über seine Adresse, statt zu warten, bis es vorbeikommt.",
        ["Reading happens straight away: change the address and Q shows the new word in the same tick. Writing happens on the tick, like every register."] =
            "Lesen passiert sofort: Ändere die Adresse, und Q zeigt das neue Wort im selben Takt. Schreiben passiert mit dem Takt, wie bei jedem Register.",
        ["Four REG4s, each one's D wired to D."] = "Vier REG4, das D von jedem mit D verbunden.",
        ["DEC2 with A0, A1 and WE as its enable: each Y goes to one register's LOAD."] =
            "DEC2 mit A0, A1 und WE als Freigabe: Jedes Y geht an das LOAD eines Registers.",
        ["Three MUX4s read: two pick within a pair using A0, the third picks the pair using A1."] =
            "Drei MUX4 lesen: Zwei wählen mit A0 innerhalb eines Paars, der dritte wählt mit A1 das Paar.",
        ["A1 A0 = 10 and WE = 1. Which word is written?"] = "A1 A0 = 10 und WE = 1. Welches Wort wird geschrieben?",
        ["10 in binary is 2."] = "10 im Binärsystem ist 2.",
        ["Word 1"] = "Wort 1",
        ["Word 2"] = "Wort 2",
        ["All of them"] = "Alle",
        ["You write 7 to word 3 on one tick. When does Q show 7 at address 3?"] = "Du schreibst in einem Takt 7 in Wort 3. Wann zeigt Q an Adresse 3 die 7?",
        ["Like every register, the word is stored on the tick."] = "Wie bei jedem Register wird das Wort mit dem Takt gespeichert.",
        ["The same tick"] = "Im selben Takt",
        ["From the next tick"] = "Ab dem nächsten Takt",
        ["Memory you can't write"] = "Speicher, den man nicht beschreiben kann",
        ["Some words never change: the code a computer runs when it switches on, the shapes of letters, tables of numbers. They go into ROM, read-only memory, set when the chip is made."] =
            "Manche Wörter ändern sich nie: der Code, den ein Computer beim Einschalten ausführt, die Formen von Buchstaben, Zahlentabellen. Sie kommen in ein ROM, einen Festwertspeicher, der festgelegt wird, wenn der Chip entsteht.",
        ["A ROM is really just a truth table: for each address it gives a word. You could build it from gates, but a ROM part lets you type the table in."] =
            "Ein ROM ist eigentlich nur eine Wahrheitstabelle: Für jede Adresse liefert es ein Wort. Du könntest es aus Gattern bauen, aber mit einem ROM-Bauteil tippst du die Tabelle einfach ein.",
        ["Place a ROM16x4 and double-click it to type its contents: one hex digit per address, address 0 first. Hex digits go from 0 to 9 and then A (10) to F (15)."] =
            "Setz ein ROM16x4 und doppelklicke es, um seinen Inhalt einzutippen: eine Hex-Ziffer pro Adresse, Adresse 0 zuerst. Hex-Ziffern gehen von 0 bis 9 und dann von A (10) bis F (15).",
        ["The digits of π are 3141592653589793. All of them are below 10, so each is one hex digit."] =
            "Die Ziffern von π sind 3141592653589793. Alle sind kleiner als 10, also ist jede eine Hex-Ziffer.",
        ["The ROM shows its contents on the part, with the word at the current address lit."] =
            "Das ROM zeigt seinen Inhalt auf dem Bauteil, und das Wort an der aktuellen Adresse leuchtet.",
        ["What does a ROM do with the word on its input?"] = "Was macht ein ROM mit dem Wort an seinem Eingang?",
        ["A ROM only has an address input. Its words are fixed."] = "Ein ROM hat nur einen Adresseingang. Seine Wörter stehen fest.",
        ["Stores it"] = "Speichert es",
        ["Nothing: its input is an address"] = "Nichts: Sein Eingang ist eine Adresse",
        ["Adds it"] = "Addiert es",
        ["Which hex digit stands for 12?"] = "Welche Hex-Ziffer steht für 12?",
        ["A is 10, B is 11, C is 12."] = "A ist 10, B ist 11, C ist 12.",
        ["Last in, first out"] = "Zuletzt hinein, zuerst hinaus",
        ["A stack works like a pile of plates: you put new ones on top and take from the top. Programs use one to remember where they came from and what they were doing."] =
            "Ein Stack funktioniert wie ein Tellerstapel: Neue kommen oben drauf, und genommen wird von oben. Programme benutzen einen, um sich zu merken, woher sie kamen und was sie gerade taten.",
        ["This stack is built from registers in a row. On a push every word moves one place down and D goes in on top. On a pop every word moves one place up and the top one is gone."] =
            "Dieser Stack besteht aus Registern in einer Reihe. Bei PUSH rückt jedes Wort einen Platz nach unten, und D kommt oben hinein. Bei POP rückt jedes Wort einen Platz nach oben, und das oberste ist weg.",
        ["Every register's LOAD is PUSH OR POP: they all move together."] = "Das LOAD jedes Registers ist PUSH OR POP: Sie bewegen sich alle zusammen.",
        ["In front of each register, a MUX4 with PUSH on SEL picks the neighbour above (on a push) or below (on a pop)."] =
            "Vor jedem Register wählt ein MUX4 mit PUSH an SEL den Nachbarn darüber (bei PUSH) oder darunter (bei POP).",
        ["The top register takes D on a push. The bottom one takes nothing on a pop: leave that MUX4 input unwired and it reads 0."] =
            "Das oberste Register nimmt bei PUSH das D. Das unterste nimmt bei POP nichts: Lass diesen MUX4-Eingang unverbunden, dann liest er 0.",
        ["Push 3, push 8, pop. What's on top?"] = "PUSH 3, PUSH 8, POP. Was liegt oben?",
        ["8 came off with the pop, so 3 is on top again."] = "Die 8 ging mit dem POP weg, also liegt wieder die 3 oben.",
        ["What happens to the bottom word when you push onto a full stack?"] =
            "Was passiert mit dem untersten Wort, wenn du auf einen vollen Stack PUSH machst?",
        ["Everything moves down one place, and the bottom word falls off."] = "Alles rückt einen Platz nach unten, und das unterste Wort fällt heraus.",
        ["It's lost"] = "Es geht verloren",
        ["It moves to the top"] = "Es rückt nach oben",
        ["The push is ignored"] = "Das PUSH wird ignoriert",
        ["First in, first out"] = "Zuerst hinein, zuerst hinaus",
        ["A queue keeps words in the order they arrived: keyboard presses, print jobs, parcels. The oldest one is served first."] =
            "Eine Warteschlange hält Wörter in der Reihenfolge, in der sie ankamen: Tastendrücke, Druckaufträge, Pakete. Das älteste wird zuerst bedient.",
        ["Moving every word on each pop would work, but there's a cheaper way: leave the words where they are and move two pointers instead. The write pointer says where the next word goes; the read pointer says where the front is."] =
            "Bei jedem POP jedes Wort zu verschieben würde gehen, aber es geht günstiger: Lass die Wörter, wo sie sind, und bewege stattdessen zwei Zeiger. Der Schreibzeiger sagt, wohin das nächste Wort kommt; der Lesezeiger sagt, wo vorne ist.",
        ["Both pointers count up and wrap around from 3 to 0, chasing each other round the four registers like hands on a clock."] =
            "Beide Zeiger zählen hoch und springen von 3 zurück auf 0. Sie jagen einander rund um die vier Register wie die Zeiger einer Uhr.",
        ["Two COUNT2s are the pointers: one counts pushes, the other pops."] = "Zwei COUNT2 sind die Zeiger: Einer zählt die PUSHs, der andere die POPs.",
        ["DEC2 with the write pointer as address and PUSH as enable picks the register that stores D."] =
            "DEC2 mit dem Schreibzeiger als Adresse und PUSH als Freigabe wählt das Register, das D speichert.",
        ["Three MUX4s with the read pointer's bits pick FRONT, just like reading RAM."] =
            "Drei MUX4 mit den Bits des Lesezeigers wählen FRONT, genau wie beim Lesen von RAM.",
        ["Push 4, push 9, pop. What's at the front?"] = "PUSH 4, PUSH 9, POP. Was steht vorne?",
        ["4 came in first, so it left first."] = "Die 4 kam zuerst, also ging sie zuerst.",
        ["What does a pop change?"] = "Was ändert ein POP?",
        ["The words stay where they are; only the front moves on."] = "Die Wörter bleiben, wo sie sind; nur vorne rückt weiter.",
        ["Every register"] = "Jedes Register",
        ["Only the read pointer"] = "Nur den Lesezeiger",
        ["The write pointer"] = "Den Schreibzeiger",
        ["Remembering what you used"] = "Sich merken, was man benutzt hat",
        ["Big memories are slow, and programs tend to use the same addresses over and over. So chips keep a small, fast cache that remembers recently used addresses and their words."] =
            "Große Speicher sind langsam, und Programme benutzen meist immer wieder dieselben Adressen. Deshalb haben Chips einen kleinen, schnellen Cache, der sich kürzlich benutzte Adressen und ihre Wörter merkt.",
        ["Before a read, the cache checks: do I have this address? If yes, that's a hit and the slow memory isn't needed. The check compares the address with the one stored, bit by bit."] =
            "Vor dem Lesen prüft der Cache: Habe ich diese Adresse? Wenn ja, ist das ein Treffer, und der langsame Speicher wird nicht gebraucht. Die Prüfung vergleicht die Adresse Bit für Bit mit der gespeicherten.",
        ["A cache also needs to know whether it holds anything at all. That's the valid bit: it starts at 0 and goes to 1 the first time something is stored."] =
            "Ein Cache muss auch wissen, ob er überhaupt etwas hält. Das ist das Gültig-Bit: Es startet bei 0 und wird 1, sobald zum ersten Mal etwas gespeichert wird.",
        ["A REG4 stores A on FILL. A HOLD with its D wired to HIGH stores 1 on FILL: that's the valid bit."] =
            "Ein REG4 speichert A bei FILL. Ein HOLD, dessen D an HIGH hängt, speichert bei FILL eine 1: Das ist das Gültig-Bit.",
        ["Two 4-bit numbers are equal when every pair of bits is equal: XNOR each pair, then AND the four results."] =
            "Zwei 4-Bit-Zahlen sind gleich, wenn jedes Bitpaar gleich ist: XNOR für jedes Paar, dann die vier Ergebnisse mit AND verknüpfen.",
        ["HIT = equal AND valid."] = "HIT = gleich AND gültig.",
        ["The cache was filled with address 5. Now A = 5. Is it a hit?"] = "Der Cache wurde mit Adresse 5 gefüllt. Jetzt ist A = 5. Ist das ein Treffer?",
        ["The stored address matches, and the valid bit is set."] = "Die gespeicherte Adresse passt, und das Gültig-Bit ist gesetzt.",
        ["Nothing was ever stored and A = 0. Why is it not a hit?"] = "Es wurde nie etwas gespeichert und A = 0. Warum ist das kein Treffer?",
        ["The tag register reads 0 too, so only the valid bit tells them apart."] =
            "Das Tag-Register liest auch 0, also unterscheidet nur das Gültig-Bit die beiden Fälle.",
        ["The valid bit is still 0"] = "Das Gültig-Bit ist noch 0",
        ["0 can't be cached"] = "0 kann nicht gecacht werden",
        ["The tag is wrong"] = "Das Tag ist falsch",
    };
}
