using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BranchPredictorGAg
{
    // Structura unei instrucțiuni din FBUBBLE.TRA
    public class BranchInstruction
    {
        public string Type { get; set; } // BT, NT, BS, BM, etc.
        public uint PC { get; set; }
        public uint Target { get; set; }
        public bool IsTaken { get; set; }

        public BranchInstruction(string line)
        {
            // Format: TYPE PC TARGET (ex: "BT 75 65" sau "NT 40 41")
            var parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3)
            {
                Type = parts[0].ToUpper();
                PC = uint.Parse(parts[1]);
                Target = uint.Parse(parts[2]);

                // Interpretare logică bazată pe FBUBBLE.TRA
                // NT = Not Taken, orice altceva (BT, BS, BM, BR) = Taken
                IsTaken = (Type != "NT");
            }
        }
    }

    // O intrare în tabela PHT
    public class PHTEntry
    {
        public ulong Tag { get; set; }     // Identificatorul unic
        public int Counter { get; set; }   // 2-bit saturating counter (0..3)
        public uint Target { get; set; }   // Adresa țintă prezisă
        public long LastUsed { get; set; } // Pentru LRU

        public PHTEntry(ulong tag)
        {
            Tag = tag;
            Counter = 0; // Inițial Strongly Not Taken (sau Weakly Taken, depinde de preferință)
            Target = 0;
            LastUsed = 0;
        }
    }

    public class SimulationResult
    {
        public int Total { get; set; }
        public int Correct { get; set; }
        public int Incorrect { get; set; }
        public int Interference { get; set; } // Target greșit deși predicția direcției era bună

        public double Accuracy => Total == 0 ? 0 : (double)Correct / Total * 100.0;
    }

    public enum ArchType { DirectMapped, FullyAssociative }

    public class GAgEngine
    {
        private int _i; // PC Low bits
        private int _k; // HR bits
        private uint _hr; // Registrul global de istorie
        private ArchType _type;

        // PHT: Folosim un Dictionary pentru flexibilitate (cheia este Indexul calculat)
        // În cazul Direct Mapped, cheia este indexul direct.
        // În cazul Fully Associative, cheia este Tag-ul, iar noi limităm dimensiunea listei.
        private List<PHTEntry> _phtList; // Folosit pt Fully Associative (pt a implementa LRU ușor)
        private PHTEntry[] _phtArray;    // Folosit pt Direct Mapped (viteză)

        private int _faSize = 128; // Dimensiunea tabelei pt Fully Associative
        private long _tick; // Ceas intern pentru LRU

        public GAgEngine(int i, int k, ArchType type, int faSize = 128)
        {
            _i = i;
            _k = k;
            _type = type;
            _faSize = faSize;
            _hr = 0;
            _tick = 0;

            if (_type == ArchType.DirectMapped)
            {
                // Dimensiunea = 2^(i+k)
                long size = (long)Math.Pow(2, i + k);
                // Protecție overflow memorie pentru demo
                if (size > 2000000) size = 2000000;
                _phtArray = new PHTEntry[size];
            }
            else
            {
                _phtList = new List<PHTEntry>();
            }
        }

        public SimulationResult Run(List<BranchInstruction> trace)
        {
            var res = new SimulationResult();

            foreach (var instr in trace)
            {
                _tick++;

                // 1. Calcul INDEX / TAG
                // Extragem PC low (i biți)
                uint maskPC = (uint)((1 << _i) - 1);
                uint pcLow = instr.PC & maskPC;

                // HR (k biți)
                uint maskHR = (uint)((1 << _k) - 1);
                uint hrVal = _hr & maskHR;

                // CONCATENAREA: PC_low (MSB) : HR (LSB)
                // Aceasta este cheia de acces în PHT
                ulong indexKey = ((ulong)pcLow << _k) | hrVal;

                // 2. Acces PHT
                PHTEntry entry = null;

                if (_type == ArchType.DirectMapped)
                {
                    // Verificăm limitele array-ului
                    if (indexKey < (ulong)_phtArray.Length)
                    {
                        if (_phtArray[indexKey] == null) _phtArray[indexKey] = new PHTEntry(indexKey);
                        entry = _phtArray[indexKey];
                    }
                }
                else // Fully Associative cu LRU
                {
                    // Căutăm intrarea existentă
                    entry = _phtList.FirstOrDefault(e => e.Tag == indexKey);

                    if (entry == null)
                    {
                        // Miss - trebuie să alocăm
                        if (_phtList.Count >= _faSize)
                        {
                            // EVACUARE LRU: Găsim elementul cu cel mai mic LastUsed
                            var lru = _phtList.OrderBy(x => x.LastUsed).First();
                            _phtList.Remove(lru);
                        }
                        entry = new PHTEntry(indexKey);
                        _phtList.Add(entry);
                    }
                }

                // Dacă nu am putut accesa intrarea (ex: index out of bounds la DM), skip
                if (entry == null) continue;

                entry.LastUsed = _tick; // Update LRU

                // 3. Predicția
                // Counter: 0,1 = Not Taken; 2,3 = Taken
                bool predictedTaken = entry.Counter >= 2;

                // 4. Verificare
                if (predictedTaken == instr.IsTaken)
                {
                    // Direcția a fost prezisă corect.
                    // Verificăm "Interferența" (Target Corectness)
                    // Dacă am prezis Taken, trebuie să fi prezis și adresa corectă.
                    if (predictedTaken)
                    {
                        if (entry.Target == instr.Target)
                        {
                            res.Correct++;
                        }
                        else
                        {
                            // Direcție bună (Taken), dar Target greșit (din cauza interferenței/suprascrierii)
                            res.Interference++;
                            // Tehnic, un procesor face flush, deci e misprediction
                            res.Incorrect++;
                        }
                    }
                    else
                    {
                        // Not Taken prezis corect (target-ul nu contează la NT de obicei)
                        res.Correct++;
                    }
                }
                else
                {
                    res.Incorrect++;
                }

                // 5. Update PHT (Training)
                if (instr.IsTaken)
                {
                    if (entry.Counter < 3) entry.Counter++;
                    entry.Target = instr.Target; // Învățăm adresa nouă
                }
                else
                {
                    if (entry.Counter > 0) entry.Counter--;
                }

                // 6. Update Global HR (Shift left + insert outcome)
                _hr = (_hr << 1) | (instr.IsTaken ? 1u : 0u);
            }

            res.Total = trace.Count;
            return res;
        }
    }
}