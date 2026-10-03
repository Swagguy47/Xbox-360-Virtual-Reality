using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace TrackingBridge
{
    internal class Config
    {
        public static float ipd = 64, fov = 90, cubicDistortion = 0.5f, distortion = 0, scale = -1;
        public static Vector3 viewOffset = new(0,0,0);

        //  config saves viewoffset as inches, but converts to meters when parsed so x360vr can more easily use it
        static float meterConversion = 0.0254f;

        public static void WriteConfig() 
        {
            var docPath = AppDomain.CurrentDomain.BaseDirectory;

            using (StreamWriter writer = new (Path.Combine(docPath, "Config.txt"))) {
                writer.WriteLine("// Rendering");
                writer.WriteLine($"ipd = {ipd}");
                writer.WriteLine($"fov = {fov}");
                writer.WriteLine($"viewOffsetX = {viewOffset.X / meterConversion}");
                writer.WriteLine($"viewOffsetY = {viewOffset.Y / meterConversion}");
                writer.WriteLine($"viewOffsetZ = {viewOffset.Z / meterConversion}");
                writer.WriteLine($"// ^ this is the relative offset of your viewpoint in inches from the GenericTracker position");
                writer.WriteLine($"// Lens Correction");
                writer.WriteLine($"cubicDistortion = {cubicDistortion}");
                writer.WriteLine($"distortion = {distortion}");
                writer.WriteLine($"scale = {scale}");
                writer.WriteLine("// Set scale to: -1 for automatic");
                writer.WriteLine("// All values are parsed as floats");
            }
        }

        public static void ReadConfig() {
            var docPath = AppDomain.CurrentDomain.BaseDirectory;
            var path = Path.Combine(docPath, "Config.txt");

            if (!File.Exists(path)) {
                WriteConfig();
                Console.WriteLine("Config file not found, generating a new one :)");
                return;
            }

            try
            {
                using (StreamReader reader = new(path))
                {
                    var cfg = reader.ReadToEnd().Split("\n");

                    int paramCount = 0;

                    for (int i = 0; i < cfg.Length; i++)
                    {
                        if (cfg[i].Contains("//"))
                            continue;
                        if (!cfg[i].Contains("="))
                            continue;

                        var values = cfg[i].Split('=');
                        values[0] = values[0].Replace(" ", "");
                        values[1] = values[1].Replace(" ", "");

                        switch (values[0])
                        {
                            case "ipd": { ipd = float.Parse(values[1]); paramCount++; break; }
                            case "fov": { fov = float.Parse(values[1]); paramCount++; break; }
                            case "viewOffsetX": { viewOffset.X = float.Parse(values[1]) * meterConversion; paramCount++; break; }
                            case "viewOffsetY": { viewOffset.Y = float.Parse(values[1]) * meterConversion; paramCount++; break; }
                            case "viewOffsetZ": { viewOffset.Z = float.Parse(values[1]) * meterConversion; paramCount++; break; }
                            case "cubicDistortion": { cubicDistortion = float.Parse(values[1]); paramCount++; break; }
                            case "distortion": { distortion = float.Parse(values[1]); paramCount++; break; }
                            case "scale": { scale = float.Parse(values[1]); paramCount++; break; }
                            default: { Console.WriteLine($"Unrecognized config parameter: '{values[0]}'"); break; }
                        }
                    }

                    if (paramCount == 8)
                        Console.WriteLine("Your config file has been applied.");
                    else
                        Console.WriteLine($"Config is missing certain parameters. Missing values will use defaults. ({paramCount} valid)");
                }
            }
            catch {
                //  for float.Parse errors
                Console.WriteLine("Oops!\nI found the config file, but one of the parameter values couldn't be parsed.\nCheck that everything is formatted correctly then we'll try this again.\n\nIf things are super broke, just delete it and a new one will be created automatically.\n");
                UI.AwaitInput();
                ReadConfig();
                //Environment.Exit(0);
            }
        }
    }
}
