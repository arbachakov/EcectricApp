using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public partial class PowerLine
    {

        public enum CabelCoreMat
        {
            [Description("Не выбрано")]
            None,

            [Description("Медь")]
            Copper,

            [Description("Алюминий")]
            Aluminium
        }

        public enum LayingEnvironment
        {
            [Description("Не выбрано")]
            None,

            [Description("Воздух")]
            Air,

            [Description("Земля")]
            Earth
        }

        public enum Phase
        {
            [Description("Не выбрано")]
            None,

            [Description("1P")]
            P1,

            [Description("3P")]
            P3
        }
        public static class EnumHelper
        {
            /// <summary>
            /// Получает текст из атрибута Description для указанного значения перечисления.
            /// </summary>
            public static string GetDescription(Enum value)
            {
                // Получаем информацию о поле перечисления
                FieldInfo field = value.GetType().GetField(value.ToString());
                if (field == null) return value.ToString();

                // Ищем атрибут Description
                DescriptionAttribute attribute = field.GetCustomAttribute<DescriptionAttribute>();
                return attribute?.Description ?? value.ToString();
            }

            /// <summary>
            /// Получает словарь всех значений перечисления с их описаниями.
            /// </summary>
            public static Dictionary<Enum, string> GetEnumDescriptions(Type enumType)
            {
                if (!enumType.IsEnum)
                    throw new ArgumentException("Тип должен быть перечислением.", nameof(enumType));

                return Enum.GetValues(enumType)
                           .Cast<Enum>()
                           .ToDictionary(e => e, e => GetDescription(e));
            }

            public static Dictionary<TEnum, string> GetEnumDescriptions<TEnum>() where TEnum : Enum
            {
                return Enum.GetValues(typeof(TEnum))
                           .Cast<TEnum>()
                           .ToDictionary(e => e, e => GetDescription(e));
            }
        }

    }


}
