using Mono.Cecil;

namespace AnalisisDLL.Service
{
    //Utilizar mono para analizar
    public class DllAnalyzer
    {
        //Util para analisis de condigo porpio no para paquetes de terceros
        public List<string> extractNamespaces(string dllPath)
        {
            var namespaces = new HashSet<string>();

            var assembly = AssemblyDefinition.ReadAssembly(dllPath);

            foreach (var module in assembly.Modules) 
            {
                foreach (var type in module.Types)
                {
                    if (!string.IsNullOrEmpty(type.Namespace))
                        namespaces.Add(type.Namespace);
                }
            }
            return namespaces.ToList();
        }

        //identificar nombre del paquete - version
        public List<(string Name, string Version)> ExtractReferencedAssemblies(string dllPath)
        {
            var readerParameters = new ReaderParameters
            {
                InMemory = true
            };

            var assembly = AssemblyDefinition.ReadAssembly(dllPath, readerParameters);

            return new List<(string, string)>
            {
                (assembly.Name.Name, assembly.Name.Version.ToString(3))
            };
        }
    }
}
