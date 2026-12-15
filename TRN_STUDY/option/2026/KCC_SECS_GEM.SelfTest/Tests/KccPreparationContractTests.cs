using System;
using System.Collections.Generic;
using KccSecsGem.Contract;
using KccSecsGem.Mapping;
using KccSecsGem.Models;

namespace KccSecsGem.SelfTest.Tests
{
    /// <summary>
    /// KCC 준비 프로젝트가 최신 v0.6의 확인된 값만 보존하고 미확정 관계를 기본값으로 만들지 않는지 검사한다.
    /// 검사는 네트워크, Native GEM Library, Reflow UI 및 회사 선택 설정을 사용하지 않으므로 실행 경로를 활성화하지 않는다.
    /// </summary>
    internal static class KccPreparationContractTests
    {
        /// <summary>프로토콜 후보, 문서 기준선, 원본 모델 및 Mapping 표현을 모두 검사한다.</summary>
        public static void RunAll()
        {
            VerifyProtocolCandidateCatalog();
            VerifyReferenceBaselineAndOpenDecisions();
            VerifyRawMessageModelsPreserveOrder();
            VerifyPanelIdentityFieldsRemainIndependent();
            VerifyMappingDistinguishesUnconfiguredAndConfigured();
        }

        /// <summary>
        /// 최신 문서에서 확인된 CEID와 RPTID만 Catalog에 존재하고 반환 목록이 외부에서 변경되지 않는지 검사한다.
        /// </summary>
        private static void VerifyProtocolCandidateCatalog()
        {
            int[] expectedCeids = { 5323, 5324, 5325, 5326, 5327, 5328, 5335 };
            int[] actualCeids = GetCeids(KccProtocolContract.GetCandidateCollectionEvents());
            AssertSequenceEqual(expectedCeids, actualCeids, "KCC v0.6 CEID candidates");

            int[] expectedReportIds = { 100, 117, 307, 500 };
            IList<int> reportIds = KccProtocolContract.GetCandidateFixedReportIds();
            AssertSequenceEqual(expectedReportIds, reportIds, "KCC v0.6 fixed Report candidates");
            AssertEqual("v0.6-260807", KccProtocolContract.SourceSpecificationRevision, "source specification revision");
            AssertEqual((byte)3, KccProtocolContract.JobDataStream, "S3F103 stream");
            AssertEqual((byte)103, KccProtocolContract.JobDataFunction, "S3F103 function");
            AssertThrows<NotSupportedException>(
                delegate { reportIds.Add(999); },
                "fixed Report candidate list must be read-only");
            AssertThrows<ArgumentOutOfRangeException>(
                delegate { new KccMappedEvent(5329); },
                "historical CEID must not enter the v0.6 mapping result");
        }

        /// <summary>
        /// 최신 두 문서만 구현 기준으로 표시되고 다섯 가지 미결 항목과 비활성 연결 범위가 유지되는지 검사한다.
        /// </summary>
        private static void VerifyReferenceBaselineAndOpenDecisions()
        {
            IList<KccReferenceDocument> documents = KccReferenceBaseline.GetDocuments();
            int plannedAuthorityCount = 0;
            int historicalCount = 0;
            for (int index = 0; index < documents.Count; index++)
            {
                if (documents[index].IsAuthoritativeAfterVerification)
                    plannedAuthorityCount++;
                if (documents[index].Role == KccReferenceRole.HistoricalComparison)
                {
                    historicalCount++;
                    AssertTrue(!documents[index].IsAuthoritativeAfterVerification, "historical document must not become an implementation authority");
                }

                AssertTrue(
                    !KccReferenceBaseline.IsCurrentlyUsableForImplementation(documents[index].FileName),
                    "unverified source document must not be currently usable for implementation");
            }

            AssertEqual(2, plannedAuthorityCount, "implementation authorities after source verification");
            AssertEqual(1, historicalCount, "historical comparison documents");
            AssertTrue(!KccReferenceBaseline.CurrentOriginalContentVerified, "current v0.6 original content must remain marked as unverified");
            AssertEqual(5, KccPreparationScope.GetOpenDecisions().Count, "open decisions");
            AssertTrue(!KccPreparationScope.IncludesCompanySelection, "company selection must remain disconnected");
            AssertTrue(!KccPreparationScope.IncludesRuntimeIntegration, "runtime integration must remain disconnected");
        }

        /// <summary>
        /// S3F103 후보와 고정 Report 모델이 필드 순서를 유지하고 CEID와 RPTID의 기본 관계를 노출하지 않는지 검사한다.
        /// </summary>
        private static void VerifyRawMessageModelsPreserveOrder()
        {
            var fields = new[]
            {
                new KccFieldValue(0, "FIRST", "A", "A-01"),
                new KccFieldValue(1, "SECOND", "U4", (uint)10)
            };
            var jobData = new KccJobDataMessage(fields, DateTime.UtcNow);
            var fixedReport = new KccFixedReportData(KccProtocolContract.ReportId100, fields);

            AssertEqual("FIRST", jobData.Fields[0].Name, "Job Data first field");
            AssertEqual("SECOND", jobData.Fields[1].Name, "Job Data second field");
            AssertEqual("FIRST", fixedReport.Fields[0].Name, "fixed Report first field");
            AssertEqual("SECOND", fixedReport.Fields[1].Name, "fixed Report second field");
            AssertTrue(typeof(KccFixedReportData).GetProperty("Ceid") == null, "fixed Report model must not define a default CEID relation");
            AssertThrows<ArgumentOutOfRangeException>(
                delegate { new KccFixedReportData(999, fields); },
                "unknown fixed Report ID must be rejected");
        }

        /// <summary>Barcode, JOBID 및 RJOBID가 서로 다른 원본 값으로 유지되고 빈 필드를 자동 보완하지 않는지 검사한다.</summary>
        private static void VerifyPanelIdentityFieldsRemainIndependent()
        {
            var context = new KccPanelContext("PANEL-1", "BARCODE-1", "JOB-1", "RJOB-1", "RECIPE-1", null);
            var barcodeOnly = new KccPanelContext(null, "BARCODE-ONLY", null, null, null, null);

            AssertEqual("BARCODE-1", context.Barcode, "Barcode value");
            AssertEqual("JOB-1", context.JobId, "JOBID value");
            AssertEqual("RJOB-1", context.RjobId, "RJOBID value");
            AssertEqual(string.Empty, barcodeOnly.JobId, "Barcode must not become JOBID");
            AssertEqual(string.Empty, barcodeOnly.RjobId, "Barcode must not become RJOBID");
        }

        /// <summary>
        /// 미합의 상태, 명시적 미보고 및 한 신호의 복수 CEID 보고를 서로 구분하여 표현할 수 있는지 검사한다.
        /// </summary>
        private static void VerifyMappingDistinguishesUnconfiguredAndConfigured()
        {
            KccEventMappingResult unconfigured = KccEventMappingResult.Unconfigured("entry/exit mapping is pending");
            KccEventMappingResult suppressed = KccEventMappingResult.Configured(new KccMappedEvent[0], "do not report this signal");
            KccEventMappingResult multiple = KccEventMappingResult.Configured(
                new[]
                {
                    new KccMappedEvent(KccProtocolContract.MachineInCeid),
                    new KccMappedEvent(KccProtocolContract.MachineStartCeid)
                },
                "example of an agreed one-to-many route");

            AssertTrue(!unconfigured.IsConfigured, "unconfigured mapping flag");
            AssertEqual(0, unconfigured.Events.Count, "unconfigured mapping events");
            AssertTrue(suppressed.IsConfigured, "explicit suppression mapping flag");
            AssertEqual(0, suppressed.Events.Count, "explicit suppression mapping events");
            AssertEqual(2, multiple.Events.Count, "one-to-many mapping events");
            AssertThrows<ArgumentException>(
                delegate
                {
                    KccEventMappingResult.Configured(
                        new[]
                        {
                            new KccMappedEvent(KccProtocolContract.UnitInCeid),
                            new KccMappedEvent(KccProtocolContract.UnitInCeid)
                        },
                        "duplicate");
                },
                "duplicate CEID mapping must be rejected");
        }

        /// <summary>Collection Event 정의 목록에서 CEID만 원래 순서대로 추출한다.</summary>
        private static int[] GetCeids(IList<KccCollectionEventDefinition> definitions)
        {
            var values = new int[definitions.Count];
            for (int index = 0; index < definitions.Count; index++)
                values[index] = definitions[index].Ceid;
            return values;
        }

        /// <summary>두 순차 목록의 길이와 각 항목이 같은지 검사한다.</summary>
        private static void AssertSequenceEqual<T>(IList<T> expected, IList<T> actual, string name)
        {
            AssertEqual(expected.Count, actual.Count, name + " count");
            for (int index = 0; index < expected.Count; index++)
                AssertEqual(expected[index], actual[index], name + " at index " + index);
        }

        /// <summary>조건이 참인지 검사하고 실패하면 항목명을 포함한 예외를 발생시킨다.</summary>
        private static void AssertTrue(bool condition, string name)
        {
            if (!condition)
                throw new InvalidOperationException("Assertion failed: " + name);
        }

        /// <summary>두 값이 같은지 검사하고 실패하면 기대 값과 실제 값을 포함한 예외를 발생시킨다.</summary>
        private static void AssertEqual<T>(T expected, T actual, string name)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new InvalidOperationException("Assertion failed: " + name + ". Expected=" + expected + ", Actual=" + actual);
        }

        /// <summary>지정한 동작이 예상 예외 형식을 발생시키는지 검사한다.</summary>
        private static void AssertThrows<TException>(Action action, string name)
            where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                return;
            }

            throw new InvalidOperationException("Assertion failed: " + name + ". Expected exception=" + typeof(TException).Name);
        }
    }
}
