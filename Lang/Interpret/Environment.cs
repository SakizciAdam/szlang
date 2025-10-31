using System;
using System.Collections.Generic;
using SZLang.Lang.Interpret;
using SZLang.Lang.Parse;

namespace SZLang.Lang
{
    public class Environment
    {
        private readonly Dictionary<string, Value> values = new Dictionary<string, Value>();
        private readonly Environment parent;
        public Dictionary<string, StructStatement> Structs = new Dictionary<string, StructStatement>();


        public Environment(Environment parent = null)
        {
            this.parent = parent;
        }


        public void Define(string name, Value value)
        {
            values[name] = value ?? new NullValue();
        }
        public void Assign(string name, Value value)
        {

           
            if (values.ContainsKey(name))
            {
                if (values[name].ConstValue)
                {
                    throw new Exception("Cannot assign to a constant value.");
                }
                values[name] = value ?? new NullValue();
                return;
            }


            if (parent != null)
            {
                parent.Assign(name, value);
                return;
            }

            throw new Exception($"Undefined variable '{name}'.");
        }

        public Value Get(string name)
        {
            if (values.ContainsKey(name))
                return values[name];

            if (parent != null)
                return parent.Get(name);

            throw new Exception($"Undefined variable '{name}'.");
        }

        public bool Exists(string name)
        {
            if (values.ContainsKey(name))
                return true;

            return parent != null && parent.Exists(name);
        }

        public Environment CreateChild()
        {
            return new Environment(this);
        }
    }
}
