/* Copyright 2018 Dawid Dyrcz 
 * See License.txt file 
 */

using System.Collections.Generic;
using Tekla.Structures.Plugins;

namespace OpenDrawingsAndRunMacro_Plugin
{
    public class OpenDrawingsAndRunMacro_StructuresData
    {

    }

    [Plugin("Open drawings and run macro 2")]
    [PluginUserInterface("OpenDrawingsAndRunMacro_Plugin.StarterForm")]
    [InputObjectDependency(InputObjectDependency.NOT_DEPENDENT)]
    public class OpenDrawingsAndRunMacroPlugin : PluginBase
    {
        public OpenDrawingsAndRunMacroPlugin(OpenDrawingsAndRunMacro_StructuresData data)
        {
            _data = data;
        }

        private OpenDrawingsAndRunMacro_StructuresData _data;

        public override List<InputDefinition> DefineInput() => new List<InputDefinition>();

        public override bool Run(List<InputDefinition> Input) => true;
    }

}
