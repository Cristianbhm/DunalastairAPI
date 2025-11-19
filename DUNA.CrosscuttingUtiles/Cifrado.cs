using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DUNA.CrosscuttingUtiles
{
    public class Cifrado
    {
        #region Variables
        private const string password = "C0B9069FBB9D4FD893B82D8B7D66E126";
        private const string salt = "0EC25EB843B04667AFE86A8980528BE6";
        private static string[] _strConecction;
        #endregion
        public static class Interno
        {
            //#region Variables

            //private const string password = "C0B9069FBB9D4FD893B82D8B7D66E126";
            //private const string salt = "0EC25EB843B04667AFE86A8980528BE6";
            //private static string[] _strConecction;
            //#endregion

            /// <summary>
            /// Convert an object to a byte array
            /// </summary>
            /// <param name="obj">Objeto a setear</param>
            /// <returns>>Objeto seteado a byte</returns>
            private static byte[] ObjectToByteArray(object obj)
            {
                if (obj == null)
                {
                    return null;
                }
                BinaryFormatter bf = new BinaryFormatter();
                MemoryStream ms = new MemoryStream();
                bf.Serialize(ms, RuntimeHelpers.GetObjectValue(obj));
                return ms.ToArray();
            }

            /// <summary>
            /// Convert a byte array to an Object
            /// </summary>
            /// <param name="arrBytes">Array a setear</param>
            /// <returns>Array seteado a objeto</returns>
            private static object ByteArrayToObject(byte[] arrBytes)
            {
                MemoryStream serializationStream = new MemoryStream();
                BinaryFormatter formatter = new BinaryFormatter();
                serializationStream.Write(arrBytes, 0, arrBytes.Length);
                serializationStream.Seek(0, SeekOrigin.Begin);
                return RuntimeHelpers.GetObjectValue(formatter.Deserialize(serializationStream));
            }

            /// <summary>
            /// Encripta / Desencripta cadena de conexion
            /// </summary>
            /// <param name="cadena">Parametros de conexion</param>
            /// <param name="opc">Si esta cifrado es "True"</param>
            /// <returns>Cadena encriptada / desencriptada</returns>
            public static string[] CifrarConexion(string[] cadena, bool opc)
            {
                string proveedor, servidor, basedatos, usuario, password, port;
                Array.Resize<string>(ref _strConecction, 6);
                if (!opc)
                {
                    _strConecction[0] = Encrypt(";Servidor=" + cadena[1] + ";");
                    _strConecction[1] = Encrypt(";BasedeDatos=" + cadena[2] + ";");
                    _strConecction[2] = Encrypt(";Usuario=" + cadena[3] + ";");
                    _strConecction[3] = Encrypt(";Password=" + cadena[4] + ";");
                }
                else if (cadena.Length > 0)
                {

                    servidor = Convert.ToString(Decrypt(cadena[1]));
                    servidor = servidor.Substring(servidor.IndexOf("Servidor="));
                    _strConecction[1] = servidor.Substring(9, servidor.IndexOf(";") - 9);

                    basedatos = Convert.ToString(Decrypt(cadena[2]));
                    basedatos = basedatos.Substring(basedatos.IndexOf("BasedeDatos="));
                    _strConecction[2] = basedatos.Substring(12, basedatos.IndexOf(";") - 12);

                    usuario = Convert.ToString(Decrypt(cadena[3]));
                    usuario = usuario.Substring(usuario.IndexOf("Usuario="));
                    _strConecction[3] = usuario.Substring(8, usuario.IndexOf(";") - 8);

                    password = Convert.ToString(Decrypt(cadena[4]));
                    password = password.Substring(password.IndexOf("Password="));
                    _strConecction[4] = password.Substring(9, password.IndexOf(";") - 9);
                }
                return _strConecction;
            }

            public static string Encrypt(string value)
            {
                DeriveBytes rgb = new Rfc2898DeriveBytes(password, Encoding.Unicode.GetBytes(salt));
                SymmetricAlgorithm algorithm = new TripleDESCryptoServiceProvider();
                byte[] rgbKey = rgb.GetBytes(algorithm.KeySize >> 3);
                byte[] rgbIV = rgb.GetBytes(algorithm.BlockSize >> 3);
                ICryptoTransform transform = algorithm.CreateEncryptor(rgbKey, rgbIV);
                using (MemoryStream buffer = new MemoryStream())
                {
                    using (CryptoStream stream = new CryptoStream(buffer, transform, CryptoStreamMode.Write))
                    {
                        using (StreamWriter writer = new StreamWriter(stream, Encoding.Unicode))
                        {
                            writer.Write(value);
                        }
                    }
                    return Convert.ToBase64String(buffer.ToArray());
                }
            }

            public static string Decrypt(string text)
            {
                DeriveBytes rgb = new Rfc2898DeriveBytes(password, Encoding.Unicode.GetBytes(salt));
                SymmetricAlgorithm algorithm = new TripleDESCryptoServiceProvider();
                byte[] rgbKey = rgb.GetBytes(algorithm.KeySize >> 3);
                byte[] rgbIV = rgb.GetBytes(algorithm.BlockSize >> 3);
                ICryptoTransform transform = algorithm.CreateDecryptor(rgbKey, rgbIV);
                using (MemoryStream buffer = new MemoryStream(Convert.FromBase64String(text)))
                {
                    using (CryptoStream stream = new CryptoStream(buffer, transform, CryptoStreamMode.Read))
                    {
                        using (StreamReader reader = new StreamReader(stream, Encoding.Unicode))
                        {
                            return reader.ReadToEnd();
                        }
                    }
                }
            }




        }
        public static class Base64
        {
            public static string Decode(string base64EncodedData)
            {
                var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
                return Encoding.UTF8.GetString(base64EncodedBytes);
            }
            public static string Encode(string plainText)
            {
                var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
                return Convert.ToBase64String(plainTextBytes);
            }

        }


        public async Task<string> Decrypt(string text)
        {
            DeriveBytes rgb = new Rfc2898DeriveBytes(password, Encoding.Unicode.GetBytes(salt));
            SymmetricAlgorithm algorithm = new TripleDESCryptoServiceProvider();
            byte[] rgbKey = rgb.GetBytes(algorithm.KeySize >> 3);
            byte[] rgbIV = rgb.GetBytes(algorithm.BlockSize >> 3);
            ICryptoTransform transform = algorithm.CreateDecryptor(rgbKey, rgbIV);
            using (MemoryStream buffer = new MemoryStream(Convert.FromBase64String(text)))
            {
                using (CryptoStream stream = new CryptoStream(buffer, transform, CryptoStreamMode.Read))
                {
                    using (StreamReader reader = new StreamReader(stream, Encoding.Unicode))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
        }

        public async Task<string> Encrypt(string value)
        {
            DeriveBytes rgb = new Rfc2898DeriveBytes(password, Encoding.Unicode.GetBytes(salt));
            SymmetricAlgorithm algorithm = new TripleDESCryptoServiceProvider();
            byte[] rgbKey = rgb.GetBytes(algorithm.KeySize >> 3);
            byte[] rgbIV = rgb.GetBytes(algorithm.BlockSize >> 3);
            ICryptoTransform transform = algorithm.CreateEncryptor(rgbKey, rgbIV);
            using (MemoryStream buffer = new MemoryStream())
            {
                using (CryptoStream stream = new CryptoStream(buffer, transform, CryptoStreamMode.Write))
                {
                    using (StreamWriter writer = new StreamWriter(stream, Encoding.Unicode))
                    {
                       await writer.WriteAsync(value);
                    }
                }
                return Convert.ToBase64String(buffer.ToArray());
            }
        }

        public async Task<string[]> CifrarConexion(string[] cadena, bool opc)
        {
            string proveedor, servidor, basedatos, usuario, password, port;
            Array.Resize<string>(ref _strConecction, 4);
            if (!opc)
            {
                _strConecction[0] = await Encrypt(";Servidor=" + cadena[0] + ";");
                _strConecction[1] = await Encrypt(";BasedeDatos=" + cadena[1] + ";");
                _strConecction[2] = await Encrypt(";Usuario=" + cadena[2] + ";");
                _strConecction[3] = await Encrypt(";Password=" + cadena[3] + ";");
            }
            else if (cadena.Length > 0)
            {

                servidor = Convert.ToString(Decrypt(cadena[0]));
                servidor = servidor.Substring(servidor.IndexOf("Servidor="));
                _strConecction[0] = servidor.Substring(9, servidor.IndexOf(";") - 9);

                basedatos = Convert.ToString(Decrypt(cadena[1]));
                basedatos = basedatos.Substring(basedatos.IndexOf("BasedeDatos="));
                _strConecction[1] = basedatos.Substring(12, basedatos.IndexOf(";") - 12);

                usuario = Convert.ToString(Decrypt(cadena[2]));
                usuario = usuario.Substring(usuario.IndexOf("Usuario="));
                _strConecction[2] = usuario.Substring(8, usuario.IndexOf(";") - 8);

                password = Convert.ToString(Decrypt(cadena[3]));
                password = password.Substring(password.IndexOf("Password="));
                _strConecction[3] = password.Substring(9, password.IndexOf(";") - 9);

            }
            return _strConecction;
        }
    }

}
