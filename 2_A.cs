string input ="""
yggvgoyggrgovrgvvogyyvvryyggygvgvvogovyovoggrrvvrovgyvyovyooggyvrgvgvrggggvrrvoggvoyogvvgvygyvgvvgyvyrgggrvggovrgvogrvrovgroorgovgggyyvoygrovyroygogogryvvgrvrroyvovyoyvvovyyogyyogvgvogvvgvgyrgvooyryrgovyvygyyrrvvvyoygyoyovyvgoryyrggvyooovgyvyoggvovyyvgororrrygorgyogggvryyryvgoorgvoyryyovgyvygogogvyvrvygrryogryoyggggryrgroorvvgrygovyvyyvgrrygvorgvooygygovrvvyoggvrgryvvvgvvgvgrgrvoygogvvvyvgvrrygvovvyyvgggvvorgoogvgyggyvvrovygyyorgvgvyoyvyvrorgryyvvogygggovggovvvggyoggvvgvgvgvvoovvovryvvvovgovgrvgooyovgoggyogvrgvgrygyyooorgogoovvyovvvoygvygygoygovgoyogvgogygovgvyggvgvgooyrrvgvggrvvgyyyyygrggvovrvgoryooyrggovvgvoogrygygorvrrrgovvyvvvogygyvygrgrgoyrvgvvrygyyogvrrgoyryrvrvyoyggyrgggyvgorvgyoggvoyvrvvorygovvygovvovvogyovvrvyogvyyrogyvvggvvygooyvggvgvvyvgoovvoggvgrvrgoyoyyovyvyoyoyvyggorvogyogyvyyyyyoygvrgggyrvgvgovyrvgogoorovgvvvgvryovgyvyvyoryoyggogorygvyrgooyvvgryyyrvyvvrgvgoorggvvgrvvgovoyvgyogvoggovoovgvgygvrvovyyovogoyvrvvgoyyovgvygvogyvvvgyyvrrrgryoyvogvvgyovovygvgggvyrggrvvvovrrorvvrgovvoorygvvvrggvgrvrgogooryooggogvoyvy
""";

var instrukce = input.ToCharArray().ToList();
var posloupnost = new List<char> { 'r', 'o', 'y', 'g', 'b', 'v' };

int index = 0;
int pocetTahu = 0;

for (int i = 0; i < instrukce.Count; i++)
{
    int novyIndex = posloupnost.IndexOf(instrukce[i]);
    int kroky = (novyIndex - index + posloupnost.Count) % posloupnost.Count;
    if (kroky == 0)
    {
    pocetTahu += posloupnost.Count;
    }
pocetTahu += kroky;
index = posloupnost.IndexOf(instrukce[i]);
}
Console.WriteLine($"Počet tahů: {pocetTahu}");