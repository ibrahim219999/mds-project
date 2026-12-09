namespace Hms.Web.Services.Research.Smart;

public sealed class SynonymDictionary
{
    private static readonly string[][] DefaultGroups =
    {
        new[] { "pacemaker", "cardiac pulse generator", "pulse generator", "cardiac pacing" },
        new[] { "defibrillator", "defib", "aed", "automated external defibrillator", "cardioverter" },
        new[] { "catheter", "cannula", "drainage tube" },
        new[] { "tracheostomy", "trach", "tracheotomy", "tracheostomy tube", "tracheal tube", "airway tube" },
        new[] { "endotracheal", "intubation", "ett", "endotracheal tube" },
        new[] { "infusion pump", "syringe pump", "iv pump", "volumetric pump" },
        new[] { "insulin pump", "insulin delivery", "diabetes pump" },
        new[] { "glucose meter", "glucometer", "blood glucose monitor", "glucose monitor" },
        new[] { "prosthesis", "implant", "endoprosthesis", "joint replacement" },
        new[] { "hip", "acetabular", "femoral head", "hip joint" },
        new[] { "knee", "tibial", "patellar", "knee joint" },
        new[] { "elbow", "elbow joint", "humeral" },
        new[] { "ventilator", "respirator", "breathing machine", "vent" },
        new[] { "resuscitator", "bag valve mask", "bvm", "manual resuscitator" },
        new[] { "sterile", "sterility", "aseptic", "sterilised", "sterilized" },
        new[] { "anesthesia", "anaesthesia", "anesthetic", "anaesthetic" },
        new[] { "anesthesia machine", "anaesthesia machine", "gas machine", "anesthesia workstation" },
        new[] { "autotransfusion", "cell salvage", "blood salvage", "autologous transfusion", "cell saver" },
        new[] { "cardiopulmonary bypass", "cpb", "heart lung machine", "bypass circuit" },
        new[] { "heat exchanger", "thermal exchanger", "heater cooler" },
        new[] { "suture", "stitch", "wound closure" },
        new[] { "clip", "vascular clip", "ligation clip", "ligating clip", "hemostatic clip" },
        new[] { "nail", "intramedullary nail", "bone nail", "fixation nail" },
        new[] { "battery", "power cell", "power source" },
        new[] { "alarm", "alert", "audible signal" },
        new[] { "leak", "leakage", "leaking", "seepage" },
        new[] { "contamination", "contaminated", "contaminant", "particulate" },
        new[] { "software", "firmware", "program error" },
        new[] { "mri", "magnetic resonance", "magnetic resonance imaging" },
        new[] { "ct", "computed tomography", "cat scan" },
        new[] { "x ray", "xray", "radiograph", "radiography" },
        new[] { "syringe", "hypodermic syringe", "injector" },
        new[] { "glove", "examination glove", "exam glove" },
        new[] { "stent", "vascular stent", "coronary stent", "scaffold" },
        new[] { "valve", "heart valve", "valvular" },
        new[] { "oxygen", "o2", "oxygen supply" },
        new[] { "monitor", "patient monitor", "monitoring system" },
        new[] { "cuff", "balloon", "inflatable cuff" },
        new[] { "drain", "drainage", "chest drain", "thoracic drain" },
        new[] { "dialysis", "hemodialysis", "haemodialysis", "renal replacement" },
        new[] { "malfunction", "failure", "defect", "fault" },
        new[] { "cardiac", "heart", "cardiovascular" },
        new[] { "fracture", "broken bone", "bone break" }
    };

    private readonly Dictionary<string, List<string>> _synonymsByTerm = new(StringComparer.Ordinal);

    public SynonymDictionary(IEnumerable<IReadOnlyCollection<string>> groups)
    {
        foreach (var group in groups)
        {
            var members = group.Select(TextNormaliser.ToPhrase).Where(m => m.Length > 0).Distinct().ToList();
            foreach (var member in members)
            {
                if (!_synonymsByTerm.TryGetValue(member, out var list))
                {
                    list = new List<string>();
                    _synonymsByTerm[member] = list;
                }

                list.AddRange(members.Where(other => other != member && !list.Contains(other)));
            }

            MaxPhraseWords = Math.Max(MaxPhraseWords, members.Select(m => m.Split(' ').Length).DefaultIfEmpty(1).Max());
        }
    }

    public static SynonymDictionary Default { get; } = new(DefaultGroups);

    public static int DefaultGroupCount => DefaultGroups.Length;

    public int MaxPhraseWords { get; private set; } = 1;

    public bool Contains(string normalisedTerm) => _synonymsByTerm.ContainsKey(normalisedTerm);

    public IReadOnlyList<string> GetSynonyms(string normalisedTerm) =>
        _synonymsByTerm.TryGetValue(normalisedTerm, out var list) ? list : Array.Empty<string>();
}
