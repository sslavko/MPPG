namespace MPPG
{
    public struct Float3Struct(float x, float y, float z)
    {
        public float X { get; internal set; } = x;
        public float Y { get; internal set; } = y;
        public float Z { get; internal set; } = z;
    }
}
