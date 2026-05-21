using System.IO;

namespace MEDataApp.Tools
{
    class ClassSerialiaze
    {
        public static void SerialiazeToXml<T>(ref T inObject, string inFileName)
        {
            if (inObject == null || inFileName == null)
                throw new ArgumentNullException();

            if (inFileName.Trim() == "")
                throw new ArgumentException();

            using (StreamWriter file = new StreamWriter(inFileName))
            {
                System.Xml.Serialization.XmlSerializer writer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                writer.Serialize(file, inObject);
            }
        }

        public static void DeserializationFromXml<T>(ref T inObject, string inFileName)
        {
            if (inObject == null || inFileName == null)
                throw new ArgumentNullException();

            if (!System.IO.File.Exists(inFileName))
                throw new FileNotFoundException();

            using (FileStream file = new FileStream(inFileName, FileMode.Open, FileAccess.Read))
            {
                System.Xml.Serialization.XmlSerializer reader = new System.Xml.Serialization.XmlSerializer(typeof(T));
                inObject = (T)reader.Deserialize(file);
            }
        }

        public static T DeserializationFromXml<T>(string inFileName)
        {
            if (string.IsNullOrWhiteSpace(inFileName))
                throw new ArgumentNullException(nameof(inFileName));

            if (!File.Exists(inFileName))
                throw new FileNotFoundException($"Файл не знайдено: {inFileName}");

            using (FileStream file = new FileStream(inFileName, FileMode.Open, FileAccess.Read))
            {
                var reader = new System.Xml.Serialization.XmlSerializer(typeof(T));
                return (T)reader.Deserialize(file);
            }
        }
    }
}
