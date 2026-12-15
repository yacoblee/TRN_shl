using System;

namespace KccSecsGem.Models
{
    /// <summary>
    /// KCC 메시지 또는 고정 Report의 필드 한 개를 원래 순서와 SECS 형식 정보와 함께 보존한다.
    /// 필드 명칭, 형식 및 값의 의미가 확정되기 전에도 수신 자료를 손실 없이 전달할 수 있도록 값 해석이나 형 변환을 수행하지 않는다.
    /// </summary>
    public sealed class KccFieldValue
    {
        /// <summary>
        /// 원본 메시지에서의 위치와 형식 정보를 유지하는 필드 값을 만든다.
        /// </summary>
        /// <param name="ordinal">원본 목록에서의 0 기반 순서이다.</param>
        /// <param name="name">합의된 필드명이 있으면 그 명칭이며, 미확정이면 빈 문자열을 사용할 수 있다.</param>
        /// <param name="secsFormat">A, U1, U2, U4, I4, F4, B, L 등 원본 SECS 형식 표기이며, 미확정이면 빈 문자열을 사용할 수 있다.</param>
        /// <param name="value">형식 해석 전 또는 해석 후의 값이다. 준비 계층은 값을 변환하거나 다른 필드에서 유도하지 않는다.</param>
        public KccFieldValue(int ordinal, string name, string secsFormat, object value)
        {
            if (ordinal < 0)
                throw new ArgumentOutOfRangeException("ordinal", "Field ordinal cannot be negative.");

            Ordinal = ordinal;
            Name = name ?? string.Empty;
            SecsFormat = secsFormat ?? string.Empty;
            Value = value;
        }

        /// <summary>원본 메시지 또는 Report 목록에서 필드가 나타난 0 기반 순서를 가져온다.</summary>
        public int Ordinal { get; private set; }

        /// <summary>현재 사양 기준으로 알고 있는 필드 명칭을 가져온다.</summary>
        public string Name { get; private set; }

        /// <summary>원본 필드의 SECS 데이터 형식 표기를 가져온다.</summary>
        public string SecsFormat { get; private set; }

        /// <summary>다른 식별자나 필드에서 유도하지 않은 원본 값을 가져온다.</summary>
        public object Value { get; private set; }
    }
}
