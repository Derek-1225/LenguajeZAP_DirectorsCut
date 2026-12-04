using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AnalizadorLexico_LenguajeZAP
{
    public class RegistroVariableAsm
    {
        public string NombreZap { get; set; }
        public string IdentificadorAsm { get; set; }
        public string TipoDato { get; set; }
        public string Segmento { get; set; }
        public string Directiva { get; set; }
        public string ValorInicial { get; set; }
    }

    public class ResultadoCodigoFinal
    {
        public string CodigoEnsamblador { get; set; }
        public List<RegistroVariableAsm> TablaVariables { get; set; } = new List<RegistroVariableAsm>();
        public List<string> PilaLlamadas { get; set; } = new List<string>();
        public string RutaAsm { get; set; }
        public string RutaObj { get; set; }
        public string RutaExe { get; set; }
        public bool ExitoEnsamblado { get; set; }
        public string LogProceso { get; set; }
        public string SalidaConsola { get; set; }
    }

    public class GeneradorCodigoFinal
    {
        private readonly string _carpetaRaizTasm;
        private readonly string _rutaDosBoxExe;

        // Rutas derivadas de tu estructura TASM
        private string CarpetaAsm => Path.Combine(_carpetaRaizTasm, "asm");
        private string CarpetaObj => Path.Combine(_carpetaRaizTasm, "obj");
        private string CarpetaExe => Path.Combine(_carpetaRaizTasm, "exe");
        private string CarpetaBin => Path.Combine(_carpetaRaizTasm, "BIN");

        public GeneradorCodigoFinal(string carpetaRaizTasm, string rutaDosBoxExe)
        {
            _carpetaRaizTasm = carpetaRaizTasm;
            _rutaDosBoxExe = rutaDosBoxExe;
        }

        /// <summary>
        /// Pipeline completo: TAC Optimizado -> .ASM -> TASM (.OBJ) -> TLINK (.EXE) -> DOSBox
        /// </summary>
        public ResultadoCodigoFinal CompilarYEjecutar(
        List<InstruccionIntermedia> tacOptimizado,
        string nombreBaseDos = "ZAP_OUT")
        {
            var resultado = new ResultadoCodigoFinal();
            var log = new StringBuilder();

            try
            {
                AsegurarDirectorios();

                // Nombre corto 8.3 para compatibilidad estricta con TASM/TLINK
                string nombreCorto = SanitizarNombreDos(nombreBaseDos);
                resultado.RutaAsm = Path.Combine(CarpetaAsm, $"{nombreCorto}.ASM");
                resultado.RutaObj = Path.Combine(CarpetaObj, $"{nombreCorto}.OBJ");
                resultado.RutaExe = Path.Combine(CarpetaExe, $"{nombreCorto}.EXE");
                string rutaSalidaTxt = Path.Combine(CarpetaExe, "SALIDA.TXT");

                // Limpiar artefactos previos
                if (File.Exists(resultado.RutaObj)) File.Delete(resultado.RutaObj);
                if (File.Exists(resultado.RutaExe)) File.Delete(resultado.RutaExe);
                if (File.Exists(rutaSalidaTxt)) File.Delete(rutaSalidaTxt);

                // 1. Traducir TAC Optimizado a Ensamblador x86 (16 bits TASM)
                log.AppendLine("[1/3] Generando código ensamblador x86 (16-bit TASM) desde TAC Optimizado...");
                string codigoAsm = TraducirTacATasm(tacOptimizado, resultado.TablaVariables, resultado.PilaLlamadas);
                resultado.CodigoEnsamblador = codigoAsm;
                File.WriteAllText(resultado.RutaAsm, codigoAsm, Encoding.ASCII);
                log.AppendLine($"      Archivo ASM generado: {resultado.RutaAsm}");

                // 2. Ensamblar con TASM y enlazar con TLINK (sin ejecutar el .EXE ni abrir DOSBox)
                log.AppendLine("[2/3] Ensamblando con TASM.EXE y enlazando con TLINK.EXE vía DOSBox...");
                EnsamblarYEnlazarEnDosBox(nombreCorto, log);

                // 3. Verificar generación del .OBJ y .EXE
                bool existeObj = File.Exists(resultado.RutaObj);
                bool existeExe = File.Exists(resultado.RutaExe);

                log.AppendLine($"[3/3] Verificación: OBJ={(existeObj ? "OK" : "NO GENERADO")}, EXE={(existeExe ? "OK" : "NO GENERADO")}");
                resultado.ExitoEnsamblado = existeExe;

                resultado.SalidaConsola = existeExe
                    ? "Ejecutable .EXE listo. Pulsa 'Ejecutar en DOSBox' o 'Capturar Salida' en la consola."
                    : "Error: No se generó el ejecutable .EXE. Revisa el código ASM o el log de TASM/TLINK.";
            }
            catch (Exception ex)
            {
                resultado.ExitoEnsamblado = false;
                log.AppendLine($"[ERROR] {ex.Message}");
                resultado.SalidaConsola = $"Excepción en fase final: {ex.Message}";
            }

            resultado.LogProceso = log.ToString();
            return resultado;
        }

        private void EnsamblarYEnlazarEnDosBox(string nombreCorto, StringBuilder log)
        {
            if (!File.Exists(_rutaDosBoxExe))
                throw new FileNotFoundException($"No se encontró DOSBox en: {_rutaDosBoxExe}");

            string rutaTasmLog = Path.Combine(CarpetaExe, "TASM_LOG.TXT");
            if (File.Exists(rutaTasmLog)) File.Delete(rutaTasmLog);

            var args = new StringBuilder();
            args.Append($"-c \"mount c \\\"{_carpetaRaizTasm}\\\"\" ");
            args.Append("-c \"c:\" ");
            args.Append($"-c \"C:\\BIN\\TASM.EXE C:\\asm\\{nombreCorto}.ASM C:\\obj\\{nombreCorto}.OBJ > C:\\exe\\TASM_LOG.TXT\" ");
            args.Append($"-c \"C:\\BIN\\TLINK.EXE C:\\obj\\{nombreCorto}.OBJ, C:\\exe\\{nombreCorto}.EXE >> C:\\exe\\TASM_LOG.TXT\" ");
            args.Append("-c \"exit\"");

            var psi = new ProcessStartInfo
            {
                FileName = _rutaDosBoxExe,
                Arguments = args.ToString(),
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var proc = Process.Start(psi))
            {
                proc?.WaitForExit(15000);
            }

            if (File.Exists(rutaTasmLog))
            {
                log.AppendLine("--- Salida de TASM / TLINK ---");
                log.AppendLine(File.ReadAllText(rutaTasmLog, Encoding.GetEncoding(437)).Trim());
            }
        }


        /// <summary>
        /// Traduce la lista de InstruccionIntermedia (TAC Optimizado) a un programa completo TASM .MODEL SMALL.
        /// </summary>
        public string TraducirTacATasm(
            List<InstruccionIntermedia> tac,
            List<RegistroVariableAsm> tablaVariables,
            List<string> pilaLlamadas)
        {
            tablaVariables.Clear();
            pilaLlamadas.Clear();

            var variablesDeclaradas = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var cadenasLiterales = new List<(string etiqueta, string texto)>();
            var firmasFunciones = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            // Primera pasada: recolectar variables, temporales, cadenas y funciones
            RecolectarSimbolos(tac, variablesDeclaradas, cadenasLiterales, firmasFunciones, tablaVariables);

            // Separar instrucciones de funciones (FUNC..ENDFUNC) del flujo principal (main)
            var funcionesAsm = new StringBuilder();
            var mainTac = new List<InstruccionIntermedia>();

            bool dentroDeFuncion = false;
            string funcionActual = "";
            var cuerpoFuncionActual = new List<InstruccionIntermedia>();

            foreach (var inst in tac)
            {
                string op = (inst.Operador ?? "").Trim();

                if (op.Equals("FUNC", StringComparison.OrdinalIgnoreCase))
                {
                    dentroDeFuncion = true;
                    funcionActual = SanitizarIdentificador(inst.Arg1);
                    cuerpoFuncionActual.Clear();
                    pilaLlamadas.Add($"[FUNC] {inst.Arg1} -> PROC {funcionActual} (Marco de pila BP + retorno AX)");
                }
                else if (op.Equals("ENDFUNC", StringComparison.OrdinalIgnoreCase))
                {
                    EmitirProcedimientoAsm(funcionActual, inst.Arg1, cuerpoFuncionActual, variablesDeclaradas, cadenasLiterales, funcionesAsm, pilaLlamadas);
                    dentroDeFuncion = false;
                    funcionActual = "";
                }
                else if (dentroDeFuncion)
                {
                    cuerpoFuncionActual.Add(inst);
                }
                else
                {
                    mainTac.Add(inst);
                }
            }

            var asm = new StringBuilder();

            // Cabecera estándar TASM 16 bits
            asm.AppendLine("; ============================================================================");
            asm.AppendLine("; CÓDIGO FINAL GENERADO POR ZAP STUDIO COMPILER (x86 16-bit TASM)");
            asm.AppendLine("; ============================================================================");
            asm.AppendLine(".MODEL SMALL");
            asm.AppendLine(".STACK 200h");
            asm.AppendLine();

            // Segmento de datos (.DATA)
            asm.AppendLine(".DATA");
            asm.AppendLine("    ; --- Registro de Variables y Temporales ---");
            foreach (var reg in tablaVariables)
            {
                asm.AppendLine($"    {reg.IdentificadorAsm,-16} {reg.Directiva} {reg.ValorInicial,-6} ; ZAP: {reg.NombreZap}");
            }

            asm.AppendLine();
            asm.AppendLine("    ; --- Constantes de Cadena y Buffers de E/S ---");
            foreach (var cad in cadenasLiterales)
            {
                // En DOS INT 21h AH=09h las cadenas terminan en '$'
                string limpia = cad.texto.Trim('"').Replace("$", "");
                asm.AppendLine($"    {cad.etiqueta,-16} DB '{limpia}', 13, 10, '$'");
            }
            asm.AppendLine("    _salto_linea     DB 13, 10, '$'");
            asm.AppendLine("    _msg_input       DB '? $'");
            asm.AppendLine("    _buf_num         DB 8 DUP('$')");
            asm.AppendLine("    _in_buffer       DB 7, 0, 7 DUP(0)");
            asm.AppendLine();

            // Segmento de código (.CODE)
            asm.AppendLine(".CODE");
            asm.AppendLine("MAIN PROC FAR");
            asm.AppendLine("    MOV AX, @DATA");
            asm.AppendLine("    MOV DS, AX");
            asm.AppendLine();
            asm.AppendLine("    ; --- Inicio de Bloque Principal (main) ---");

            var parametrosPendientes = new List<string>();
            int contadorSaltos = 0;

            foreach (var inst in mainTac)
            {
                EmitirInstruccionTac(inst, variablesDeclaradas, cadenasLiterales, parametrosPendientes, asm, pilaLlamadas, ref contadorSaltos, false);
            }

            asm.AppendLine();
            asm.AppendLine("    ; --- Fin del Programa (Retorno a DOS) ---");
            asm.AppendLine("    MOV AX, 4C00h");
            asm.AppendLine("    INT 21h");
            asm.AppendLine("MAIN ENDP");
            asm.AppendLine();

            // Procedimientos de usuario (Funciones ZAP)
            if (funcionesAsm.Length > 0)
            {
                asm.AppendLine("; ============================================================================");
                asm.AppendLine("; PROCEDIMIENTOS / FUNCIONES DE USUARIO");
                asm.AppendLine("; ============================================================================");
                asm.Append(funcionesAsm);
                asm.AppendLine();
            }

            // Rutinas auxiliares de consola DOS (Imprimir número y Leer número)
            EmitirRutinasAuxiliaresDos(asm);

            asm.AppendLine("END MAIN");

            return asm.ToString();
        }

        private void EmitirProcedimientoAsm(
            string nombreProc,
            string nombreOriginalZap,
            List<InstruccionIntermedia> cuerpo,
            Dictionary<string, string> variablesDeclaradas,
            List<(string etiqueta, string texto)> cadenasLiterales,
            StringBuilder sb,
            List<string> pilaLlamadas)
        {
            sb.AppendLine($"{nombreProc} PROC NEAR ; Función ZAP: {nombreOriginalZap}");
            sb.AppendLine("    PUSH BP");
            sb.AppendLine("    MOV BP, SP");

            // Detectar parámetros usados dentro de la función para mapearlos desde la pila [BP + offset]
            // En convención stdcall/pascal inversa: último argumento empujado está en [BP+4], anterior en [BP+6], etc.
            var paramsDetectados = DetectarParametrosFuncion(cuerpo);
            for (int i = 0; i < paramsDetectados.Count; i++)
            {
                int offset = 4 + (paramsDetectados.Count - 1 - i) * 2;
                string varAsm = variablesDeclaradas[paramsDetectados[i]];
                sb.AppendLine($"    MOV AX, [BP+{offset}] ; Cargar parámetro {paramsDetectados[i]}");
                sb.AppendLine($"    MOV {varAsm}, AX");
                pilaLlamadas.Add($"  -> Parámetro {paramsDetectados[i]} en [BP+{offset}]");
            }

            var parametrosPendientes = new List<string>();
            int contadorSaltos = 0;

            foreach (var inst in cuerpo)
            {
                EmitirInstruccionTac(inst, variablesDeclaradas, cadenasLiterales, parametrosPendientes, sb, pilaLlamadas, ref contadorSaltos, true);
            }

            sb.AppendLine($"FIN_{nombreProc}:");
            sb.AppendLine("    POP BP");
            sb.AppendLine("    RET");
            sb.AppendLine($"{nombreProc} ENDP");
            sb.AppendLine();
        }

        private List<string> DetectarParametrosFuncion(List<InstruccionIntermedia> cuerpo)
        {
            var asignadasLocales = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var parametros = new List<string>();

            foreach (var inst in cuerpo)
            {
                string op = (inst.Operador ?? "").Trim();

                // Si se lee una variable $var antes de haberla asignado localmente, es un parámetro
                foreach (var arg in new[] { inst.Arg1, inst.Arg2 })
                {
                    if (!string.IsNullOrEmpty(arg) && arg.StartsWith("$") &&
                        !asignadasLocales.Contains(arg) && !parametros.Contains(arg))
                    {
                        parametros.Add(arg);
                    }
                }

                if (!string.IsNullOrEmpty(inst.Resultado) && inst.Resultado.StartsWith("$") &&
                    op != "ifFalse" && op != "ifTrue")
                {
                    asignadasLocales.Add(inst.Resultado);
                }
            }

            return parametros;
        }

        private void EmitirInstruccionTac(
            InstruccionIntermedia inst,
            Dictionary<string, string> variables,
            List<(string etiqueta, string texto)> cadenas,
            List<string> parametrosPendientes,
            StringBuilder asm,
            List<string> pilaLlamadas,
            ref int contadorSaltos,
            bool dentroFuncion)
        {
            string op = (inst.Operador ?? "").Trim();
            asm.AppendLine($"    ; TAC: {inst}");

            switch (op)
            {
                case "LABEL":
                    asm.AppendLine($"{SanitizarEtiqueta(inst.Arg1)}:");
                    break;

                case "JUMP":
                    asm.AppendLine($"    JMP {SanitizarEtiqueta(inst.Arg1)}");
                    break;

                case "=":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, AX");
                    break;

                case "+":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine($"    ADD AX, {ResolverOperando(inst.Arg2, variables)}");
                    asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, AX");
                    break;

                case "-":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine($"    SUB AX, {ResolverOperando(inst.Arg2, variables)}");
                    asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, AX");
                    break;

                case "*":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine($"    MOV BX, {ResolverOperando(inst.Arg2, variables)}");
                    asm.AppendLine("    IMUL BX");
                    asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, AX");
                    break;

                case "/":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine("    CWD");
                    asm.AppendLine($"    MOV BX, {ResolverOperando(inst.Arg2, variables)}");
                    asm.AppendLine("    IDIV BX");
                    asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, AX");
                    break;

                case "%":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine("    CWD");
                    asm.AppendLine($"    MOV BX, {ResolverOperando(inst.Arg2, variables)}");
                    asm.AppendLine("    IDIV BX");
                    asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, DX");
                    break;

                case "^":
                    {
                        string lblLoop = $"_POW_L{contadorSaltos}";
                        string lblEnd = $"_POW_E{contadorSaltos}";
                        contadorSaltos++;

                        asm.AppendLine("    MOV AX, 1");
                        asm.AppendLine($"    MOV BX, {ResolverOperando(inst.Arg1, variables)}");
                        asm.AppendLine($"    MOV CX, {ResolverOperando(inst.Arg2, variables)}");
                        asm.AppendLine($"{lblLoop}:");
                        asm.AppendLine("    CMP CX, 0");
                        asm.AppendLine($"    JLE {lblEnd}");
                        asm.AppendLine("    IMUL BX");
                        asm.AppendLine("    DEC CX");
                        asm.AppendLine($"    JMP {lblLoop}");
                        asm.AppendLine($"{lblEnd}:");
                        asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, AX");
                        break;
                    }

                case "==":
                case "!=":
                case "<":
                case "<=":
                case ">":
                case ">=":
                    {
                        string lblTrue = $"_CMP_T{contadorSaltos}";
                        string lblFin = $"_CMP_F{contadorSaltos}";
                        contadorSaltos++;

                        string saltoCond = ObtenerSaltoCondicional(op);
                        asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                        asm.AppendLine($"    CMP AX, {ResolverOperando(inst.Arg2, variables)}");
                        asm.AppendLine($"    {saltoCond} {lblTrue}");
                        asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, 0");
                        asm.AppendLine($"    JMP {lblFin}");
                        asm.AppendLine($"{lblTrue}:");
                        asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, 1");
                        asm.AppendLine($"{lblFin}:");
                        break;
                    }

                case "ifFalse":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine("    CMP AX, 0");
                    asm.AppendLine($"    JE {SanitizarEtiqueta(inst.Resultado)}");
                    break;

                case "ifTrue":
                    asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    asm.AppendLine("    CMP AX, 0");
                    asm.AppendLine($"    JNE {SanitizarEtiqueta(inst.Resultado)}");
                    break;

                case "PARAM":
                    parametrosPendientes.Add(inst.Arg1);
                    break;

                case "CALL":
                    {
                        string procAsm = SanitizarIdentificador(inst.Arg1);
                        int numArgs = parametrosPendientes.Count;

                        // Empujar parámetros en orden hacia la pila
                        foreach (var p in parametrosPendientes)
                        {
                            asm.AppendLine($"    MOV AX, {ResolverOperando(p, variables)}");
                            asm.AppendLine("    PUSH AX");
                        }

                        asm.AppendLine($"    CALL {procAsm}");

                        // Limpiar argumentos de la pila (2 bytes por argumento)
                        if (numArgs > 0)
                        {
                            asm.AppendLine($"    ADD SP, {numArgs * 2}");
                        }

                        // Guardar valor retornado en AX si tiene variable destino
                        if (!string.IsNullOrEmpty(inst.Resultado) && inst.Resultado != "-")
                        {
                            asm.AppendLine($"    MOV {ResolverOperando(inst.Resultado, variables)}, AX");
                        }

                        pilaLlamadas.Add($"[CALL] {inst.Arg1}({string.Join(", ", parametrosPendientes)}) -> SP ajustado +{numArgs * 2} bytes");
                        parametrosPendientes.Clear();
                        break;
                    }

                case "RETURN":
                    if (!string.IsNullOrEmpty(inst.Arg1) && inst.Arg1 != "-")
                    {
                        asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                    }
                    if (dentroFuncion)
                    {
                        // Buscar nombre del proc actual en el último comentario o saltar a salida limpia
                        asm.AppendLine("    POP BP");
                        asm.AppendLine("    RET");
                    }
                    break;

                case "PRINT":
                    if (!string.IsNullOrEmpty(inst.Arg1) && inst.Arg1.StartsWith("\""))
                    {
                        var cad = cadenas.FirstOrDefault(c => c.texto == inst.Arg1);
                        if (!string.IsNullOrEmpty(cad.etiqueta))
                        {
                            asm.AppendLine($"    LEA DX, {cad.etiqueta}");
                            asm.AppendLine("    MOV AH, 09h");
                            asm.AppendLine("    INT 21h");
                        }
                    }
                    else
                    {
                        asm.AppendLine($"    MOV AX, {ResolverOperando(inst.Arg1, variables)}");
                        asm.AppendLine("    CALL PRINT_INT");
                        asm.AppendLine("    LEA DX, _salto_linea");
                        asm.AppendLine("    MOV AH, 09h");
                        asm.AppendLine("    INT 21h");
                    }
                    break;

                case "INPUT":
                    asm.AppendLine("    LEA DX, _msg_input");
                    asm.AppendLine("    MOV AH, 09h");
                    asm.AppendLine("    INT 21h");
                    asm.AppendLine("    CALL READ_INT");
                    asm.AppendLine($"    MOV {ResolverOperando(inst.Arg1, variables)}, AX");
                    break;
            }
        }

        private void RecolectarSimbolos(
            List<InstruccionIntermedia> tac,
            Dictionary<string, string> variables,
            List<(string etiqueta, string texto)> cadenas,
            Dictionary<string, List<string>> firmasFunciones,
            List<RegistroVariableAsm> tablaVariables)
        {
            int strIdx = 0;

            void RegistrarVar(string token, string tipo)
            {
                if (string.IsNullOrWhiteSpace(token) || token == "-") return;
                if (int.TryParse(token, out _)) return;
                if (token.StartsWith("\"")) return;
                if (variables.ContainsKey(token)) return;

                string idAsm = SanitizarIdentificador(token);
                variables[token] = idAsm;
                tablaVariables.Add(new RegistroVariableAsm
                {
                    NombreZap = token,
                    IdentificadorAsm = idAsm,
                    TipoDato = tipo,
                    Segmento = ".DATA",
                    Directiva = "DW",
                    ValorInicial = "0"
                });
            }

            foreach (var inst in tac)
            {
                string op = (inst.Operador ?? "").Trim();

                if (op == "LABEL" || op == "JUMP" || op == "FUNC" || op == "ENDFUNC" || op == "CALL")
                {
                    continue;
                }

                if (op == "PRINT" && !string.IsNullOrEmpty(inst.Arg1) && inst.Arg1.StartsWith("\""))
                {
                    if (!cadenas.Any(c => c.texto == inst.Arg1))
                    {
                        cadenas.Add(($"_str_{strIdx++}", inst.Arg1));
                    }
                    continue;
                }

                if (op == "ifFalse" || op == "ifTrue")
                {
                    RegistrarVar(inst.Arg1, "Temporal / Condición (16-bit)");
                    continue;
                }

                RegistrarVar(inst.Arg1, inst.Arg1 != null && inst.Arg1.StartsWith("$") ? "Variable Entera (16-bit)" : "Temporal (16-bit)");
                RegistrarVar(inst.Arg2, inst.Arg2 != null && inst.Arg2.StartsWith("$") ? "Variable Entera (16-bit)" : "Temporal (16-bit)");
                RegistrarVar(inst.Resultado, inst.Resultado != null && inst.Resultado.StartsWith("$") ? "Variable Entera (16-bit)" : "Temporal (16-bit)");
            }
        }

        private string ResolverOperando(string operando, Dictionary<string, string> variables)
        {
            if (string.IsNullOrWhiteSpace(operando)) return "0";
            if (int.TryParse(operando, out int literal)) return literal.ToString();
            if (variables.TryGetValue(operando, out string varAsm)) return varAsm;
            return SanitizarIdentificador(operando);
        }

        private string SanitizarIdentificador(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "v_tmp";
            string limpio = nombre.Trim();
            if (limpio.StartsWith("$"))
                limpio = "v_" + limpio.Substring(1);
            else if (char.IsDigit(limpio[0]))
                limpio = "n_" + limpio;

            return limpio.Replace("-", "_").Replace(".", "_");
        }

        private string SanitizarEtiqueta(string etiqueta)
        {
            return "LBL_" + SanitizarIdentificador(etiqueta);
        }

        private string SanitizarNombreDos(string nombre)
        {
            string soloAlnum = new string(nombre.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray()).ToUpperInvariant();
            if (string.IsNullOrEmpty(soloAlnum)) soloAlnum = "ZAP_OUT";
            return soloAlnum.Length > 8 ? soloAlnum.Substring(0, 8) : soloAlnum;
        }

        private string ObtenerSaltoCondicional(string opRelacional)
        {
            switch (opRelacional)
            {
                case "==": return "JE";
                case "!=": return "JNE";
                case "<": return "JL";
                case "<=": return "JLE";
                case ">": return "JG";
                case ">=": return "JGE";
                default: return "JE";
            }
        }

        private void EmitirRutinasAuxiliaresDos(StringBuilder asm)
        {
            asm.AppendLine("; ============================================================================");
            asm.AppendLine("; RUTINAS AUXILIARES DE CONSOLA DOS (INT 21h)");
            asm.AppendLine("; ============================================================================");
            asm.AppendLine("PRINT_INT PROC NEAR");
            asm.AppendLine("    PUSH AX");
            asm.AppendLine("    PUSH BX");
            asm.AppendLine("    PUSH CX");
            asm.AppendLine("    PUSH DX");
            asm.AppendLine("    MOV CX, 0");
            asm.AppendLine("    MOV BX, 10");
            asm.AppendLine("    CMP AX, 0");
            asm.AppendLine("    JGE _PI_POS");
            asm.AppendLine("    PUSH AX");
            asm.AppendLine("    MOV DL, '-'");
            asm.AppendLine("    MOV AH, 02h");
            asm.AppendLine("    INT 21h");
            asm.AppendLine("    POP AX");
            asm.AppendLine("    NEG AX");
            asm.AppendLine("_PI_POS:");
            asm.AppendLine("    MOV DX, 0");
            asm.AppendLine("    DIV BX");
            asm.AppendLine("    PUSH DX");
            asm.AppendLine("    INC CX");
            asm.AppendLine("    CMP AX, 0");
            asm.AppendLine("    JNE _PI_POS");
            asm.AppendLine("_PI_PRINT:");
            asm.AppendLine("    POP DX");
            asm.AppendLine("    ADD DL, '0'");
            asm.AppendLine("    MOV AH, 02h");
            asm.AppendLine("    INT 21h");
            asm.AppendLine("    LOOP _PI_PRINT");
            asm.AppendLine("    POP DX");
            asm.AppendLine("    POP CX");
            asm.AppendLine("    POP BX");
            asm.AppendLine("    POP AX");
            asm.AppendLine("    RET");
            asm.AppendLine("PRINT_INT ENDP");
            asm.AppendLine();
            asm.AppendLine("READ_INT PROC NEAR");
            asm.AppendLine("    PUSH BX");
            asm.AppendLine("    PUSH CX");
            asm.AppendLine("    PUSH DX");
            asm.AppendLine("    PUSH SI");
            asm.AppendLine("    LEA DX, _in_buffer");
            asm.AppendLine("    MOV AH, 0Ah");
            asm.AppendLine("    INT 21h");
            asm.AppendLine("    LEA DX, _salto_linea");
            asm.AppendLine("    MOV AH, 09h");
            asm.AppendLine("    INT 21h");
            asm.AppendLine("    LEA SI, _in_buffer + 2");
            asm.AppendLine("    MOV CL, [_in_buffer + 1]");
            asm.AppendLine("    MOV CH, 0");
            asm.AppendLine("    MOV AX, 0");
            asm.AppendLine("    MOV BX, 10");
            asm.AppendLine("_RI_LOOP:");
            asm.AppendLine("    CMP CX, 0");
            asm.AppendLine("    JE _RI_DONE");
            asm.AppendLine("    MUL BX");
            asm.AppendLine("    MOV DL, [SI]");
            asm.AppendLine("    SUB DL, '0'");
            asm.AppendLine("    MOV DH, 0");
            asm.AppendLine("    ADD AX, DX");
            asm.AppendLine("    INC SI");
            asm.AppendLine("    DEC CX");
            asm.AppendLine("    JMP _RI_LOOP");
            asm.AppendLine("_RI_DONE:");
            asm.AppendLine("    POP SI");
            asm.AppendLine("    POP DX");
            asm.AppendLine("    POP CX");
            asm.AppendLine("    POP BX");
            asm.AppendLine("    RET");
            asm.AppendLine("READ_INT ENDP");
            asm.AppendLine();
        }

        /// <summary>
        /// Lanza DOSBox montando la carpeta TASM como C:, ensambla con TASM, enlaza con TLINK y ejecuta el .EXE.
        /// </summary>
        private void EjecutarPipelineEnDosBox(string nombreCorto, bool mantenerAbierta, StringBuilder log)
        {
            if (!File.Exists(_rutaDosBoxExe))
                throw new FileNotFoundException($"No se encontró DOSBox en: {_rutaDosBoxExe}");

            // 1. Pasada silenciosa para generar .OBJ, .EXE y capturar salida en SALIDA.TXT
            var argsSilencioso = new StringBuilder();
            argsSilencioso.Append($"-c \"mount c \\\"{_carpetaRaizTasm}\\\"\" ");
            argsSilencioso.Append("-c \"c:\" ");
            argsSilencioso.Append($"-c \"C:\\BIN\\TASM.EXE C:\\asm\\{nombreCorto}.ASM C:\\obj\\{nombreCorto}.OBJ > C:\\exe\\TASM_LOG.TXT\" ");
            argsSilencioso.Append($"-c \"C:\\BIN\\TLINK.EXE C:\\obj\\{nombreCorto}.OBJ, C:\\exe\\{nombreCorto}.EXE >> C:\\exe\\TASM_LOG.TXT\" ");
            argsSilencioso.Append($"-c \"C:\\exe\\{nombreCorto}.EXE > C:\\exe\\SALIDA.TXT\" ");
            argsSilencioso.Append("-c \"exit\"");

            var psiBuild = new ProcessStartInfo
            {
                FileName = _rutaDosBoxExe,
                Arguments = argsSilencioso.ToString(),
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var proc = Process.Start(psiBuild))
            {
                proc?.WaitForExit(15000);
            }

            string tasmLogPath = Path.Combine(CarpetaExe, "TASM_LOG.TXT");
            if (File.Exists(tasmLogPath))
            {
                log.AppendLine("--- Salida de TASM / TLINK ---");
                log.AppendLine(File.ReadAllText(tasmLogPath, Encoding.GetEncoding(437)).Trim());
            }

            // 2. Si el usuario quiere ver la consola interactiva de DOSBox ejecutando el .EXE
            if (mantenerAbierta && File.Exists(Path.Combine(CarpetaExe, $"{nombreCorto}.EXE")))
            {
                var argsConsola = new StringBuilder();
                argsConsola.Append($"-c \"mount c \\\"{_carpetaRaizTasm}\\\"\" ");
                argsConsola.Append("-c \"c:\" ");
                argsConsola.Append("-c \"cls\" ");
                argsConsola.Append($"-c \"C:\\exe\\{nombreCorto}.EXE\" ");

                Process.Start(new ProcessStartInfo
                {
                    FileName = _rutaDosBoxExe,
                    Arguments = argsConsola.ToString(),
                    UseShellExecute = true
                });
            }
        }

        private void AsegurarDirectorios()
        {
            if (!Directory.Exists(_carpetaRaizTasm))
                throw new DirectoryNotFoundException($"No existe la carpeta raíz TASM: {_carpetaRaizTasm}");

            Directory.CreateDirectory(CarpetaAsm);
            Directory.CreateDirectory(CarpetaObj);
            Directory.CreateDirectory(CarpetaExe);
        }

        public static List<InstruccionIntermedia> ParsearTacDesdeTexto(string textoPanelMirilla)
        {
            var lista = new List<InstruccionIntermedia>();
            if (string.IsNullOrWhiteSpace(textoPanelMirilla)) return lista;

            string[] lineas = textoPanelMirilla.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            bool enSeccionTac = false;

            foreach (string rawLine in lineas)
            {
                string linea = rawLine.Trim();
                if (string.IsNullOrEmpty(linea)) continue;

                if (linea.StartsWith("--- TAC OPTIMIZADO", StringComparison.OrdinalIgnoreCase))
                {
                    enSeccionTac = true;
                    continue;
                }

                if (enSeccionTac && linea.StartsWith("---", StringComparison.OrdinalIgnoreCase))
                {
                    // Termina la sección TAC optimizado (por ejemplo al llegar a --- CÓDIGO P OPTIMIZADO ---)
                    break;
                }

                if (!enSeccionTac) continue;

                InstruccionIntermedia inst = ParsearLineaTac(linea);
                if (inst != null)
                    lista.Add(inst);
            }

            return lista;
        }

        private static InstruccionIntermedia ParsearLineaTac(string linea)
        {
            // Etiqueta: L0:
            if (linea.EndsWith(":") && !linea.StartsWith("func ", StringComparison.OrdinalIgnoreCase))
            {
                return new InstruccionIntermedia("LABEL", linea.TrimEnd(':').Trim(), "-", "-");
            }

            // Función: func $Suma:
            if (linea.StartsWith("func ", StringComparison.OrdinalIgnoreCase))
            {
                string nombre = linea.Substring(5).Trim().TrimEnd(':').Trim();
                return new InstruccionIntermedia("FUNC", nombre, "-", "-");
            }

            // Fin función: endfunc $Suma
            if (linea.StartsWith("endfunc ", StringComparison.OrdinalIgnoreCase))
            {
                string nombre = linea.Substring(8).Trim();
                return new InstruccionIntermedia("ENDFUNC", nombre, "-", "-");
            }

            // Parámetro: param 5
            if (linea.StartsWith("param ", StringComparison.OrdinalIgnoreCase))
            {
                return new InstruccionIntermedia("PARAM", linea.Substring(6).Trim(), "-", "-");
            }

            // Retorno: return t1 o return
            if (linea.Equals("return", StringComparison.OrdinalIgnoreCase))
            {
                return new InstruccionIntermedia("RETURN", "-", "-", "-");
            }
            if (linea.StartsWith("return ", StringComparison.OrdinalIgnoreCase))
            {
                return new InstruccionIntermedia("RETURN", linea.Substring(7).Trim(), "-", "-");
            }

            // Salto incondicional: goto L1
            if (linea.StartsWith("goto ", StringComparison.OrdinalIgnoreCase))
            {
                return new InstruccionIntermedia("JUMP", linea.Substring(5).Trim(), "-", "-");
            }

            // Salto condicional: ifFalse t2 goto L0 / ifTrue t2 goto L0
            if (linea.StartsWith("ifFalse ", StringComparison.OrdinalIgnoreCase) ||
                linea.StartsWith("ifTrue ", StringComparison.OrdinalIgnoreCase))
            {
                bool esFalse = linea.StartsWith("ifFalse ", StringComparison.OrdinalIgnoreCase);
                string resto = linea.Substring(esFalse ? 8 : 7).Trim();
                int idxGoto = resto.IndexOf(" goto ", StringComparison.OrdinalIgnoreCase);
                if (idxGoto > 0)
                {
                    string cond = resto.Substring(0, idxGoto).Trim();
                    string lbl = resto.Substring(idxGoto + 6).Trim();
                    return new InstruccionIntermedia(esFalse ? "ifFalse" : "ifTrue", cond, "-", lbl);
                }
            }

            // Impresión: print $x o print "Hola"
            if (linea.StartsWith("print ", StringComparison.OrdinalIgnoreCase))
            {
                return new InstruccionIntermedia("PRINT", linea.Substring(6).Trim(), "-", "-");
            }

            // Lectura: input $x
            if (linea.StartsWith("input ", StringComparison.OrdinalIgnoreCase))
            {
                return new InstruccionIntermedia("INPUT", linea.Substring(6).Trim(), "-", "-");
            }

            // Asignación o llamada: destino = expr
            int idxIgual = linea.IndexOf('=');
            if (idxIgual > 0 && linea[idxIgual - 1] != '!' && linea[idxIgual - 1] != '<' && linea[idxIgual - 1] != '>' && linea[idxIgual + 1] != '=')
            {
                string dest = linea.Substring(0, idxIgual).Trim();
                string expr = linea.Substring(idxIgual + 1).Trim();

                // Llamada: $x = call $Suma, 2
                if (expr.StartsWith("call ", StringComparison.OrdinalIgnoreCase))
                {
                    string argsCall = expr.Substring(5).Trim();
                    string[] partesCall = argsCall.Split(',');
                    string funcName = partesCall[0].Trim();
                    string numArgs = partesCall.Length > 1 ? partesCall[1].Trim() : "0";
                    return new InstruccionIntermedia("CALL", funcName, numArgs, dest);
                }

                // Operación binaria: t1 = $x + $y
                string[] ops = { "==", "!=", "<=", ">=", "<", ">", "+", "-", "*", "/", "%", "^" };
                foreach (string op in ops)
                {
                    int posOp = expr.IndexOf($" {op} ", StringComparison.Ordinal);
                    if (posOp > 0)
                    {
                        string arg1 = expr.Substring(0, posOp).Trim();
                        string arg2 = expr.Substring(posOp + op.Length + 2).Trim();
                        return new InstruccionIntermedia(op, arg1, arg2, dest);
                    }
                }

                // Asignación simple: $x = 1
                return new InstruccionIntermedia("=", expr, "-", dest);
            }

            // Llamada sin asignación: call $Suma, 2
            if (linea.StartsWith("call ", StringComparison.OrdinalIgnoreCase))
            {
                string argsCall = linea.Substring(5).Trim();
                string[] partesCall = argsCall.Split(',');
                string funcName = partesCall[0].Trim();
                string numArgs = partesCall.Length > 1 ? partesCall[1].Trim() : "0";
                return new InstruccionIntermedia("CALL", funcName, numArgs, "-");
            }

            return null;
        }


        public string EjecutarExeEnDosBox(string nombreBaseDos, bool interactivo = true, string rutaSalidaCapturada = null)
        {
            if (!File.Exists(_rutaDosBoxExe))
                throw new FileNotFoundException($"No se encontró DOSBox en: {_rutaDosBoxExe}");

            string nombreCorto = SanitizarNombreDos(nombreBaseDos);
            string rutaExe = Path.Combine(CarpetaExe, $"{nombreCorto}.EXE");

            if (!File.Exists(rutaExe))
                throw new FileNotFoundException($"No existe el ejecutable: {rutaExe}");

            var args = new StringBuilder();
            args.Append($"-c \"mount c \\\"{_carpetaRaizTasm}\\\"\" ");
            args.Append("-c \"c:\" ");

            if (!string.IsNullOrEmpty(rutaSalidaCapturada))
            {
                args.Append($"-c \"C:\\exe\\{nombreCorto}.EXE > C:\\exe\\SALIDA.TXT\" ");
                if (!interactivo)
                    args.Append("-c \"exit\"");
            }
            else
            {
                args.Append("-c \"cls\" ");
                args.Append($"-c \"C:\\exe\\{nombreCorto}.EXE\" ");
            }

            var psi = new ProcessStartInfo
            {
                FileName = _rutaDosBoxExe,
                Arguments = args.ToString(),
                UseShellExecute = true
            };

            using (var proc = Process.Start(psi))
            {
                if (!interactivo && proc != null)
                    proc.WaitForExit(15000);
            }

            if (!string.IsNullOrEmpty(rutaSalidaCapturada) && File.Exists(rutaSalidaCapturada))
                return File.ReadAllText(rutaSalidaCapturada, Encoding.GetEncoding(437));

            return "(Ejecutable enviado a DOSBox)";
        }
    }
}