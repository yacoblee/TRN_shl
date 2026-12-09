using DeokilDIA.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DeokilDIA.Data
{
    public sealed class DeokilInspectionResultJournalEntry
    {
        public long RequestId { get; set; }
        public DeokilMesInspectionDeliveryStatus Status { get; set; } =
            DeokilMesInspectionDeliveryStatus.Pending;
        public DateTime CreatedUtc { get; set; }
        public DateTime UpdatedUtc { get; set; }
        public string LastMessage { get; set; } = "";
        public int LaneNo { get; set; }
        public int InputCount { get; set; }
        public string BarcodeType { get; set; } = "";
        public bool CanProceed { get; set; }
        public string RejectionReason { get; set; } = "";
        public DateTime BarcodeReadTime { get; set; }
        public DateTime PcbLoadedTime { get; set; }
        public bool EmployeeIdentityVerified { get; set; }
        public DeokilReflowResult Result { get; set; } = new DeokilReflowResult();
        public DeokilMesInspectionResultAcknowledgement Acknowledgement { get; set; }

        public DeokilInspectionResultJournalEntry Clone()
        {
            return new DeokilInspectionResultJournalEntry
            {
                RequestId = RequestId,
                Status = Status,
                CreatedUtc = CreatedUtc,
                UpdatedUtc = UpdatedUtc,
                LastMessage = LastMessage ?? "",
                LaneNo = LaneNo,
                InputCount = InputCount,
                BarcodeType = BarcodeType ?? "",
                CanProceed = CanProceed,
                RejectionReason = RejectionReason ?? "",
                BarcodeReadTime = BarcodeReadTime,
                PcbLoadedTime = PcbLoadedTime,
                EmployeeIdentityVerified = EmployeeIdentityVerified,
                Result = CloneResult(Result),
                Acknowledgement = CloneAcknowledgement(Acknowledgement)
            };
        }

        private static DeokilReflowResult CloneResult(DeokilReflowResult source)
        {
            source = source ?? new DeokilReflowResult();
            return new DeokilReflowResult
            {
                MainBarcode = source.MainBarcode ?? "",
                EquipmentId = source.EquipmentId ?? "",
                OxygenPpm = source.OxygenPpm ?? "",
                ConveyorSpeed = source.ConveyorSpeed ?? "",
                MasterFileName = source.MasterFileName ?? "",
                TopMeasuredValues = source.TopMeasuredValues ?? "",
                BotMeasuredValues = source.BotMeasuredValues ?? "",
                EmployeeId = source.EmployeeId ?? "",
                Result = source.Result ?? ""
            };
        }

        private static DeokilMesInspectionResultAcknowledgement CloneAcknowledgement(
            DeokilMesInspectionResultAcknowledgement source)
        {
            if (source == null) { return null; }
            return new DeokilMesInspectionResultAcknowledgement
            {
                RequestId = source.RequestId,
                MainBarcode = source.MainBarcode ?? "",
                EquipmentId = source.EquipmentId ?? "",
                DeliveryStatus = source.DeliveryStatus,
                TrCode = source.TrCode,
                PacketId = source.PacketId,
                ErrGu = source.ErrGu,
                MsgCd = source.MsgCd ?? "",
                Msg = source.Msg ?? "",
                Body = source.Body ?? "",
                RecordCount = source.RecordCount,
                IsError = source.IsError,
                IsAccepted = source.IsAccepted
            };
        }
    }

    // Pending-only write-ahead journal. TR95032 is a one-way report, so entries
    // are removed after the guarded TCP write completes. Only statuses that
    // prove transmission never started are retried; unknown write states remain
    // for operator review to avoid duplicate registration.
    public sealed class DeokilInspectionResultJournal
    {
        private const int CurrentVersion = 1;
        private readonly object _sync = new object();
        private readonly string _filePath;
        private readonly string _backupPath;

        public string FilePath => _filePath;

        public DeokilInspectionResultJournal()
            : this(Path.Combine(Application.StartupPath, "MES", "DeokilInspectionResults.json"))
        {
        }

        internal DeokilInspectionResultJournal(string filePath)
        {
            _filePath = Path.GetFullPath(filePath);
            _backupPath = _filePath + ".bak";
        }

        public IList<DeokilInspectionResultJournalEntry> LoadPending()
        {
            lock (_sync)
            {
                return ReadDocument().Entries.Select(entry => entry.Clone()).ToList();
            }
        }

        public void Upsert(DeokilInspectionResultJournalEntry entry)
        {
            if (entry == null || entry.RequestId <= 0)
            {
                throw new ArgumentException("A positive TR95032 request ID is required.", nameof(entry));
            }

            lock (_sync)
            {
                DeokilInspectionResultJournalDocument document = ReadDocument();
                int index = document.Entries.FindIndex(item => item.RequestId == entry.RequestId);
                DeokilInspectionResultJournalEntry snapshot = entry.Clone();
                if (index >= 0) { document.Entries[index] = snapshot; }
                else { document.Entries.Add(snapshot); }
                document.Entries = document.Entries.OrderBy(item => item.RequestId).ToList();
                WriteDocument(document);
            }
        }

        public void RemoveCompleted(long requestId)
        {
            if (requestId <= 0) { return; }
            lock (_sync)
            {
                DeokilInspectionResultJournalDocument document = ReadDocument();
                int removed = document.Entries.RemoveAll(item => item.RequestId == requestId);
                if (removed > 0) { WriteDocument(document); }
            }
        }

        private DeokilInspectionResultJournalDocument ReadDocument()
        {
            if (!File.Exists(_filePath))
            {
                if (File.Exists(_backupPath)) { return ReadDocumentFile(_backupPath); }
                return new DeokilInspectionResultJournalDocument();
            }

            try { return ReadDocumentFile(_filePath); }
            catch (Exception primaryError)
            {
                if (!File.Exists(_backupPath)) { throw; }
                try { return ReadDocumentFile(_backupPath); }
                catch (Exception backupError)
                {
                    throw new InvalidDataException("TR95032 pending journal and backup are unreadable.",
                        new AggregateException(primaryError, backupError));
                }
            }
        }

        private static DeokilInspectionResultJournalDocument ReadDocumentFile(string path)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            DeokilInspectionResultJournalDocument document =
                JsonConvert.DeserializeObject<DeokilInspectionResultJournalDocument>(json);
            if (document == null) { throw new InvalidDataException("TR95032 pending journal is empty."); }
            if (document.Entries == null) { document.Entries = new List<DeokilInspectionResultJournalEntry>(); }
            return document;
        }

        private void WriteDocument(DeokilInspectionResultJournalDocument document)
        {
            document = document ?? new DeokilInspectionResultJournalDocument();
            document.Version = CurrentVersion;
            if (document.Entries == null) { document.Entries = new List<DeokilInspectionResultJournalEntry>(); }

            string directory = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(directory)) { Directory.CreateDirectory(directory); }

            string tempPath = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                byte[] bytes = new UTF8Encoding(false).GetBytes(
                    JsonConvert.SerializeObject(document, Formatting.Indented));
                using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write,
                    FileShare.None, 4096, FileOptions.WriteThrough))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }

                if (!File.Exists(_filePath))
                {
                    File.Move(tempPath, _filePath);
                    return;
                }

                try
                {
                    File.Replace(tempPath, _filePath, _backupPath, true);
                }
                catch (PlatformNotSupportedException)
                {
                    ReplaceWithRecoverableRename(tempPath);
                }
                catch (NotSupportedException)
                {
                    ReplaceWithRecoverableRename(tempPath);
                }
                catch (IOException)
                {
                    ReplaceWithRecoverableRename(tempPath);
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); }
                    catch (Exception) { }
                }
            }
        }

        private void ReplaceWithRecoverableRename(string tempPath)
        {
            if (File.Exists(_backupPath)) { File.Delete(_backupPath); }
            File.Move(_filePath, _backupPath);
            try
            {
                File.Move(tempPath, _filePath);
            }
            catch
            {
                if (!File.Exists(_filePath) && File.Exists(_backupPath))
                {
                    File.Move(_backupPath, _filePath);
                }
                throw;
            }
        }

        private sealed class DeokilInspectionResultJournalDocument
        {
            public int Version { get; set; } = CurrentVersion;
            public List<DeokilInspectionResultJournalEntry> Entries { get; set; } =
                new List<DeokilInspectionResultJournalEntry>();
        }
    }
}
