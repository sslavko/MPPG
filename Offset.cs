namespace MPPG
{
    public partial class Offset : Form
    {
        public Float3Struct OffsetValue { get; private set; }
        public Offset(Float3Struct initialOffset)
        {
            InitializeComponent();

            OffsetValue = initialOffset;

            offsetX.Value = (decimal)initialOffset.X;
            offsetY.Value = (decimal)initialOffset.Y;
            offsetZ.Value = (decimal)initialOffset.Z;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            OffsetValue = new Float3Struct((float)offsetX.Value, (float)offsetY.Value, (float)offsetZ.Value);
        }
    }
}