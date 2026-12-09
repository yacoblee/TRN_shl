using System;
using KccSecsGem.SelfTest.Tests;

namespace KccSecsGem.SelfTest
{
    /// <summary>
    /// 외부 Test Framework나 실제 HSMS 세션 없이 준비 계약을 검증하는 Console 진입점이다.
    /// 실패 시 예외 내용과 0이 아닌 종료 코드를 반환하여 개발 PC와 Build Script에서 같은 결과를 확인할 수 있다.
    /// </summary>
    internal static class Program
    {
        /// <summary>모든 준비 계약 검사를 실행하고 성공 시 0, 실패 시 1을 반환한다.</summary>
        private static int Main()
        {
            try
            {
                KccPreparationContractTests.RunAll();
                Console.WriteLine("KCC SECS/GEM preparation self-test passed.");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(exception);
                return 1;
            }
        }
    }
}
