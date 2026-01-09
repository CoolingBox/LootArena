// 文件：Vint.cs
// 作者：铸梦XY
// 描述：定点数工具,int储存计算小数
// 日期：2025/05/07 19:31

namespace TinyFramework;

using System;

//long a = 1000000;
//long b = 10000;
//a = a + b;


//long value = (long)(b * 1000 * 1.0f / a);

//Console.WriteLine($"{b * 1000 * 1.0f}/{a} 乘法扩大  =" + value);
////Example6();
//long value2 = (long)((b << 10) * 1.0f / a);
//Console.WriteLine($"10000000/1010000  移位运算 =" + value2);
//Console.ReadKey();
//为什莫采用x1024 而不是 x1000  因为程序中 2的次幂运算是最快的，一个字节是1024 byte 那么 1 这个数字就是由1024个字节组成的，
//因为我们是要给数字做一个扩大处理，来解决浮点数问题， 所以我们在运算的时候，1000和1024 是有差别的， 这个时候我们可以把一个int数值理解为一个byte字节
// 而1024个byte才代表一个值，而我们把一个字节扩大1000倍很显然是不准的，这种不准在数值计算量大的时候就会显现出来，会造成数值误差。
//所以说 1024 才是准确的一个倍数，我们使用这个值进行扩大之后，能够保证我们在计算中不会出现偏差。
//下面老师拿一个扩大1024 和扩大1000的例子，让大家看一下为什莫会有偏差。
[Serializable]
public struct VInt:IComparable<VInt>
{
    private long i;
    //位移计数
    const int FIX_MULTIPLE = 1024;
    
    // 最大安全乘数，避免乘法溢出
    const long MAX_SAFE_MULTIPLIER = long.MaxValue / FIX_MULTIPLE;

    public static readonly VInt one = new VInt((long)FIX_MULTIPLE);
    public int Int => (int)i;
    public float RawFloat => i * 1.0f / FIX_MULTIPLE;
    public int RawInt => (int)i / FIX_MULTIPLE;
    
    
    /// <summary>
    /// 显示指定小数位数
    /// </summary>
    /// <param name="digits">小数位数</param>
    public float ShowFloat(int digits = 1) => (float)Math.Round(RawFloat, digits);

    /// <summary>
    /// 转换为字符串，可指定小数位数
    /// </summary>
    public string ToString(int digits = -1) {
        if (digits >= 0) {
            return Math.Round(RawFloat, digits).ToString($"F{digits}");
        }
        return RawFloat.ToString();
    }
    
    /// <summary>
    /// 转换为百分比字符串
    /// </summary>
    public string ToPercentage(int digits = 1) {
        return (RawFloat * 100).ToString($"F{digits}") + "%";
    }

    private VInt(long i)
    {
        this.i = i;
    }
    public VInt(int i)
    {
        this.i = i * FIX_MULTIPLE;
    }
    public VInt(float f)
    {
        i = (int)Math.Round(f * 1.0f * FIX_MULTIPLE);
    }

    public override bool Equals(object o)
    {
        if (o == null)
        {
            return false;
        }
        VInt vInt = (VInt)o;
        return i == vInt.i;
    }

    public override int GetHashCode()
    {
        return i.GetHashCode();
    }

    public static VInt Min(VInt a, VInt b)
    {
        return new VInt(Math.Min(a.i, b.i));
    }

    public static VInt Max(VInt a, VInt b)
    {
        return new VInt(Math.Max(a.i, b.i));
    }

    public override string ToString()
    {
        return RawFloat.ToString();
    }


    /// <summary>
    /// 比较
    /// </summary>
    public int CompareTo(VInt other)
    {
        return i.CompareTo(other.i);
    }


    public static explicit operator VInt(float f)
    {
        return new VInt((int)Math.Round((double)(f * 1.0f * FIX_MULTIPLE)));
    }

    public static implicit operator VInt(int i)
    {

        return new VInt(i);
    }

    public static explicit operator float(VInt ob)
    {
        return (float)ob.i * 1.0f / FIX_MULTIPLE;
    }

    public static explicit operator long(VInt ob)
    {
        return (long)ob.i;
    }

    public static VInt operator +(VInt a, VInt b)
    {
        return new VInt(a.i + b.i);
    }

    public static VInt operator -(VInt a, VInt b)
    {
        return new VInt(a.i - b.i);
    }

    public static VInt operator *(VInt a, VInt b)
    {if (a.i == 0 || b.i == 0)
            return zero;
            
        // 使用绝对值进行检查
        long absA = Math.Abs(a.i);
        long absB = Math.Abs(b.i);
        
        // 检查是否会导致溢出
        if (absA > MAX_SAFE_MULTIPLIER / absB)
        {
            // 返回最大值或最小值，根据符号决定
            return (a.i * b.i) > 0 ? maxValue : minValue;
        }
        
        long value = a.i * b.i;
        
        
        if (value >= 0)
        {
            value /= FIX_MULTIPLE;
        }
        else
        {
            value = -(-value / FIX_MULTIPLE);
        }
        return new VInt(value);
    }

    public static VInt operator /(VInt a, VInt b)
    {
        return new VInt((a.i * FIX_MULTIPLE / b.i));
    }
    public static bool operator ==(VInt a, VInt b)
    {
        return a.i == b.i;
    }
    public static VInt operator -(VInt a)
    {
        return new VInt(-a.i);
    }

    public static bool operator !=(VInt a, VInt b)
    {
        return a.i != b.i;
    }

    public static bool operator >(VInt a, VInt b)
    {
        return a.i > b.i;
    }
    public static bool operator <(VInt a, VInt b)
    {
        return a.i < b.i;
    }
    public static bool operator >=(VInt a, VInt b)
    {
        return a.i >= b.i;
    }
    public static bool operator <=(VInt a, VInt b)
    {
        return a.i <= b.i;
    }
    public static VInt operator >>(VInt value, int moveCount)
    {
        if (value.i >= 0)
        {
            return new VInt(value.i >> moveCount);
        }
        else
        {
            return new VInt(-(-value.i >> moveCount));
        }

    }
    public static VInt operator <<(VInt value, int moveCount)
    {
        return new VInt(value.i << moveCount);
    }
    
    /// <summary>
    /// 绝对值
    /// </summary>
    public static VInt Abs(VInt value) {
        return new VInt(Math.Abs(value.i));
    }
    
    /// <summary>
    /// 平方根
    /// </summary>
    public static VInt Sqrt(VInt value) {
        if (value.i < 0) {
            throw new ArgumentException("Cannot calculate square root of negative number");
        }
        double sqrtValue = Math.Sqrt(value.i);
        return new VInt((long)(sqrtValue * FIX_MULTIPLE));
    }
    
    /// <summary>
    /// 幂运算
    /// </summary>
    public static VInt Pow(VInt value, int exponent) {
        if (exponent < 0) {
            throw new ArgumentException("Negative exponents not supported");
        }
        if (exponent == 0) return one;
        if (exponent == 1) return value;
        
        VInt result = value;
        for (int i = 1; i < exponent; i++) {
            result *= value;
        }
        return result;
    }
    
    /// <summary>
    /// 限制数值在指定范围内
    /// </summary>
    public static VInt Clamp(VInt value, VInt min, VInt max) {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }
    
    /// <summary>
    /// 线性插值
    /// </summary>
    public static VInt Lerp(VInt a, VInt b, VInt t) {
        t = Clamp(t, VInt.zero, VInt.one);
        return a + (b - a) * t;
    }
    
    /// <summary>
    /// 从字符串解析VInt
    /// </summary>
    public static VInt Parse(string s) {
        if (float.TryParse(s, out float result)) {
            return new VInt(result);
        }
        throw new ArgumentException($"Cannot parse '{s}' as VInt");
    }
    
    /// <summary>
    /// 尝试从字符串解析VInt
    /// </summary>
    public static bool TryParse(string s, out VInt result) {
        result = default;
        if (float.TryParse(s, out float floatResult)) {
            result = new VInt(floatResult);
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// 零值
    /// </summary>
    public static readonly VInt zero = new VInt(0);
    
    /// <summary>
    /// 最大值
    /// </summary>
    public static readonly VInt maxValue = new VInt(long.MaxValue / FIX_MULTIPLE);
    
    /// <summary>
    /// 最小值
    /// </summary>
    public static readonly VInt minValue = new VInt(long.MinValue / FIX_MULTIPLE);
    
    /// <summary>
    /// 获取符号：-1, 0, 1
    /// </summary>
    public int Sign {
        get {
            if (i > 0) return 1;
            if (i < 0) return -1;
            return 0;
        }
    }
    
    /// <summary>
    /// 是否为负数
    /// </summary>
    public bool IsNegative => i < 0;
    
    /// <summary>
    /// 是否为零
    /// </summary>
    public bool IsZero => i == 0;
}
