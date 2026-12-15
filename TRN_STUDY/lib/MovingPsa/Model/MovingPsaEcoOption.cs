namespace MovingPsa.Model
{
    public sealed class MovingPsaEcoOption
    {
        public int Index { get; set; }
        public int SwingTimeSec { get; set; }
        public int O2Ppm { get; set; }
        public string DisplayName { get; set; }

        public override string ToString()
        {
            if (!string.IsNullOrWhiteSpace(DisplayName))
            {
                return DisplayName;
            }

            // Built-in PSA 설정창과 같은 표기 방향: 번호_O2PPM.
            // Swing Time은 우측 시간 표시와 중복되므로 콤보 표기에서는 제외한다.
            return (Index + 1).ToString() + "_" + O2Ppm.ToString();
        }
    }
}
