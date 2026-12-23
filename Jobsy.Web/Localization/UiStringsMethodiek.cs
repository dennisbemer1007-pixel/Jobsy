namespace Jobsy.Web.Localization;

/// <summary>
/// Public method page (<c>/methodiek</c>). The Dutch text is fixed copy: keep it word for word.
/// <c>**bold**</c> and <c>_emphasis_</c> are rendered by <c>EmphasizedText</c>.
/// </summary>
public static class UiStringsMethodiek
{
    public static void MergeAll(
        Dictionary<string, string> nl, Dictionary<string, string> en,
        Dictionary<string, string> pl, Dictionary<string, string> ro,
        Dictionary<string, string> ar)
    {
        void Add(string key, string nlText, string enText, string plText, string roText, string arText)
        {
            nl[key] = nlText;
            en[key] = enText;
            pl[key] = plText;
            ro[key] = roText;
            ar[key] = arText;
        }

        Add("Footer.Method", "Onze methodiek", "Our method", "Nasza metoda", "Metoda noastră", "منهجيتنا");
        Add("Method.LinkIntro",
            "Wil je weten waar onze vragenlijsten op zijn gebaseerd?",
            "Want to know what our questionnaires are based on?",
            "Chcesz wiedzieć, na czym opierają się nasze kwestionariusze?",
            "Vrei să știi pe ce se bazează chestionarele noastre?",
            "هل تريد أن تعرف على ماذا تستند استبياناتنا؟");
        Add("Method.LinkLabel",
            "Lees hoe Lobsy werkt",
            "Read how Lobsy works",
            "Przeczytaj, jak działa Lobsy",
            "Citește cum funcționează Lobsy",
            "اقرأ كيف يعمل Lobsy");

        Add("Method.Seo.Title",
            "Hoe werkt Lobsy? — Onze methodiek",
            "How does Lobsy work? — Our method",
            "Jak działa Lobsy? — Nasza metoda",
            "Cum funcționează Lobsy? — Metoda noastră",
            "كيف يعمل Lobsy؟ — منهجيتنا");
        Add("Method.Seo.Description",
            "Waar de vragenlijsten van Lobsy op zijn gebaseerd, en wat ze wel en niet zijn. Voor scholen, ouders en werkgevers.",
            "What the Lobsy questionnaires are based on, and what they are and are not. For schools, parents and employers.",
            "Na czym opierają się kwestionariusze Lobsy oraz czym są, a czym nie są. Dla szkół, rodziców i pracodawców.",
            "Pe ce se bazează chestionarele Lobsy și ce sunt sau nu sunt ele. Pentru școli, părinți și angajatori.",
            "على ماذا تستند استبيانات Lobsy، وما هي وما ليست عليه. للمدارس والأهل وأصحاب العمل.");

        Add("Method.Title",
            "Hoe werkt Lobsy? Onze methodiek in het kort",
            "How does Lobsy work? Our method in brief",
            "Jak działa Lobsy? Nasza metoda w skrócie",
            "Cum funcționează Lobsy? Metoda noastră pe scurt",
            "كيف يعمل Lobsy؟ منهجيتنا باختصار");
        Add("Method.Intro1",
            "Bij Lobsy helpen we leerlingen, kandidaten en werkgevers om op een toegankelijke, eerlijke manier inzicht te krijgen in **wie iemand is, waar iemand energie van krijgt, wat iemand in de praktijk laat zien en in welke omgeving iemand tot zijn recht komt**.",
            "At Lobsy we help pupils, candidates and employers gain insight, in an accessible and honest way, into **who someone is, what gives someone energy, what someone shows in practice and in which environment someone thrives**.",
            "W Lobsy pomagamy uczniom, kandydatom i pracodawcom w przystępny i uczciwy sposób zrozumieć, **kim ktoś jest, co daje mu energię, co pokazuje w praktyce i w jakim otoczeniu najlepiej się rozwija**.",
            "La Lobsy îi ajutăm pe elevi, candidați și angajatori să înțeleagă, într-un mod accesibil și onest, **cine este cineva, ce îi dă energie, ce arată în practică și în ce mediu se simte cel mai bine**.",
            "في Lobsy نساعد التلاميذ والمرشحين وأصحاب العمل على أن يفهموا بطريقة سهلة وصادقة **من هو الشخص، وما الذي يمنحه الطاقة، وما الذي يُظهره في الواقع، وفي أي بيئة يكون في أفضل حالاته**.");
        Add("Method.Intro2",
            "We vinden het belangrijk om daar **volledig transparant** over te zijn. Geen mooie verkoopverhalen, maar helder uitleggen waar onze vragenlijsten op zijn gebaseerd — én wat ze wel en niet zijn.",
            "We believe it is important to be **fully transparent** about this. No sales talk, but a clear explanation of what our questionnaires are based on — and what they are and are not.",
            "Ważne jest dla nas, aby być w tym **w pełni przejrzystymi**. Żadnych haseł reklamowych, tylko jasne wyjaśnienie, na czym opierają się nasze kwestionariusze — oraz czym są, a czym nie są.",
            "Pentru noi este important să fim **complet transparenți** în această privință. Fără povești de vânzare, ci o explicație clară a ceea ce stă la baza chestionarelor noastre — și a ceea ce sunt și nu sunt ele.",
            "من المهم لنا أن نكون **شفافين تمامًا** في هذا. لا كلام تسويقي، بل شرح واضح لما تستند إليه استبياناتنا — وما هي وما ليست عليه.");

        Add("Method.Blocks.Title",
            "Vier losse bouwstenen die elkaar aanvullen",
            "Four separate building blocks that complement each other",
            "Cztery osobne elementy, które się uzupełniają",
            "Patru componente separate care se completează",
            "أربعة عناصر منفصلة يكمل بعضها بعضًا");
        Add("Method.Blocks.Lead",
            "In plaats van alles op één hoop te gooien, meet Lobsy vier verschillende kanten los van elkaar:",
            "Instead of lumping everything together, Lobsy measures four different sides separately:",
            "Zamiast wrzucać wszystko do jednego worka, Lobsy mierzy osobno cztery różne strony:",
            "În loc să pună totul laolaltă, Lobsy măsoară separat patru laturi diferite:",
            "بدلًا من خلط كل شيء معًا، يقيس Lobsy أربعة جوانب مختلفة كلًا على حدة:");
        Add("Method.Block1.Title",
            "Persoonlijkheid (geïnspireerd op de Big Five / IPIP):",
            "Personality (inspired by the Big Five / IPIP):",
            "Osobowość (inspirowana Wielką Piątką / IPIP):",
            "Personalitate (inspirată de Big Five / IPIP):",
            "الشخصية (مستوحاة من العوامل الخمسة الكبرى / IPIP):");
        Add("Method.Block1.Body",
            "Hoe reageer je van nature op nieuwe dingen, structuur, drukte, anderen en spanning?",
            "How do you naturally respond to new things, structure, busyness, other people and tension?",
            "Jak z natury reagujesz na nowe rzeczy, strukturę, zgiełk, innych ludzi i napięcie?",
            "Cum reacționezi în mod natural la lucruri noi, structură, agitație, alți oameni și tensiune?",
            "كيف تتفاعل بطبيعتك مع الأشياء الجديدة والنظام والزحام والآخرين والتوتر؟");
        Add("Method.Block2.Title",
            "Interesses (geïnspireerd op Holland RIASEC):",
            "Interests (inspired by Holland RIASEC):",
            "Zainteresowania (inspirowane modelem RIASEC Hollanda):",
            "Interese (inspirate de modelul RIASEC al lui Holland):",
            "الاهتمامات (مستوحاة من نموذج هولاند RIASEC):");
        Add("Method.Block2.Body",
            "Van wat voor soort activiteiten en beroepen krijg je energie? Door elk type los te waarderen ontstaan duidelijke voorkeuren in plaats van vlakke gemiddelden.",
            "What kinds of activities and occupations give you energy? Rating each type separately produces clear preferences instead of flat averages.",
            "Jakie zajęcia i zawody dają Ci energię? Osobna ocena każdego typu pokazuje wyraźne preferencje zamiast płaskich średnich.",
            "Ce fel de activități și meserii îți dau energie? Evaluând fiecare tip separat apar preferințe clare în loc de medii plate.",
            "أي نوع من الأنشطة والمهن يمنحك الطاقة؟ تقييم كل نوع على حدة يُظهر تفضيلات واضحة بدلًا من متوسطات متقاربة.");
        Add("Method.Block3.Title",
            "Competenties (gedrags- en situatievragen):",
            "Competencies (behaviour and situation questions):",
            "Kompetencje (pytania o zachowania i sytuacje):",
            "Competențe (întrebări despre comportament și situații):",
            "الكفاءات (أسئلة عن السلوك والمواقف):");
        Add("Method.Block3.Body",
            "Wat _doe_ je concreet op school, thuis of op je werk — zoals samenwerken, plannen, communiceren, doorzetten, problemen oplossen en creatief denken? Competenties zijn leerbaar gedrag en worden daarom los van persoonlijkheid gemeten.",
            "What do you actually _do_ at school, at home or at work — such as working together, planning, communicating, persevering, solving problems and thinking creatively? Competencies are behaviour you can learn, so they are measured separately from personality.",
            "Co konkretnie _robisz_ w szkole, w domu lub w pracy — na przykład współpraca, planowanie, komunikacja, wytrwałość, rozwiązywanie problemów i kreatywne myślenie? Kompetencje to zachowania, których można się nauczyć, dlatego mierzymy je oddzielnie od osobowości.",
            "Ce _faci_ concret la școală, acasă sau la muncă — cum ar fi să colaborezi, să planifici, să comunici, să perseverezi, să rezolvi probleme și să gândești creativ? Competențele sunt comportamente care se învață și de aceea sunt măsurate separat de personalitate.",
            "ما الذي _تفعله_ فعليًا في المدرسة أو المنزل أو العمل — مثل التعاون والتخطيط والتواصل والمثابرة وحل المشكلات والتفكير الإبداعي؟ الكفاءات سلوك يمكن تعلّمه، ولذلك تُقاس بشكل منفصل عن الشخصية.");
        Add("Method.Block4.Title",
            "Werkomgeving & waarden (geïnspireerd op OCP / Schwartz):",
            "Work environment & values (inspired by OCP / Schwartz):",
            "Środowisko pracy i wartości (inspirowane OCP / Schwartzem):",
            "Mediu de lucru și valori (inspirate de OCP / Schwartz):",
            "بيئة العمل والقيم (مستوحاة من OCP / Schwartz):");
        Add("Method.Block4.Body",
            "In wat voor soort omgeving voel je je thuis (bijvoorbeeld rustig zelfstandig of juist dynamisch in een team) en wat vind je belangrijk?",
            "In what kind of environment do you feel at home (for example calm and independent, or dynamic in a team) and what matters to you?",
            "W jakim otoczeniu czujesz się u siebie (na przykład spokojnie i samodzielnie albo dynamicznie w zespole) i co jest dla Ciebie ważne?",
            "În ce fel de mediu te simți acasă (de exemplu liniștit și independent sau, dimpotrivă, dinamic într-o echipă) și ce este important pentru tine?",
            "في أي نوع من البيئات تشعر بالراحة (مثلًا بهدوء واستقلالية أو بحيوية ضمن فريق) وما المهم بالنسبة لك؟");

        Add("Method.Is.Title",
            "Wat Lobsy wél is — en wat niet",
            "What Lobsy is — and what it is not",
            "Czym Lobsy jest — a czym nie jest",
            "Ce este Lobsy — și ce nu este",
            "ما هو Lobsy — وما ليس عليه");
        Add("Method.Is.YesLabel", "Wel:", "It is:", "Jest:", "Este:", "هو:");
        Add("Method.Is.Yes",
            "Lobsy is een **gespreks-, reflectie- en ontwikkelinstrument**. De uitkomst geeft herkenbare taal en concrete aanknopingspunten voor een goed gesprek in de klas, thuis, met een loopbaancoach of tijdens een kennismaking met een werkgever.",
            "Lobsy is a **tool for conversation, reflection and development**. The outcome offers recognisable language and concrete starting points for a good conversation in class, at home, with a career coach or when getting to know an employer.",
            "Lobsy to **narzędzie do rozmowy, refleksji i rozwoju**. Wynik daje zrozumiały język i konkretne punkty wyjścia do dobrej rozmowy w klasie, w domu, z doradcą zawodowym lub podczas pierwszego spotkania z pracodawcą.",
            "Lobsy este un **instrument pentru conversație, reflecție și dezvoltare**. Rezultatul oferă un limbaj ușor de recunoscut și puncte de pornire concrete pentru o discuție bună în clasă, acasă, cu un consilier de carieră sau la prima întâlnire cu un angajator.",
            "Lobsy هو **أداة للحوار والتأمل والتطور**. تقدم النتيجة لغة مفهومة ونقاط انطلاق ملموسة لحديث جيد في الصف أو في المنزل أو مع مستشار مهني أو أثناء التعارف مع صاحب عمل.");
        Add("Method.Is.NoLabel", "Niet:", "It is not:", "Nie jest:", "Nu este:", "ليس:");
        Add("Method.Is.No",
            "Lobsy is **geen COTAN-gevalideerde psychologische selectietest** en geen diagnostisch instrument. Een Lobsy-rapport mag nooit als enige beslisgrond worden gebruikt om iemand af te wijzen of in een hokje te plaatsen. Zeker bij kinderen in groep 7 en 8 is een profiel altijd een **momentopname**: interesses en vaardigheden ontwikkelen zich nog volop.",
            "Lobsy is **not a COTAN-validated psychological selection test** and not a diagnostic instrument. A Lobsy report may never be used as the only basis for rejecting someone or putting them in a box. Especially for children in the last two years of primary school (groep 7 and 8), a profile is always a **snapshot**: interests and skills are still developing.",
            "Lobsy **nie jest psychologicznym testem selekcyjnym zatwierdzonym przez COTAN** ani narzędziem diagnostycznym. Raport Lobsy nigdy nie może być jedyną podstawą do odrzucenia kogoś lub zaszufladkowania. Zwłaszcza u dzieci z dwóch ostatnich klas szkoły podstawowej (groep 7 i 8) profil jest zawsze **obrazem chwili**: zainteresowania i umiejętności wciąż się rozwijają.",
            "Lobsy **nu este un test psihologic de selecție validat de COTAN** și nici un instrument de diagnostic. Un raport Lobsy nu poate fi folosit niciodată ca singur motiv pentru a respinge pe cineva sau pentru a-i pune o etichetă. Mai ales la copiii din ultimii doi ani de școală primară (groep 7 și 8), un profil este întotdeauna o **imagine de moment**: interesele și abilitățile sunt încă în plină dezvoltare.",
            "Lobsy **ليس اختبار اختيار نفسيًا معتمدًا من COTAN** وليس أداة تشخيص. لا يجوز أبدًا استخدام تقرير Lobsy كسبب وحيد لرفض شخص أو تصنيفه. وخصوصًا لدى الأطفال في آخر سنتين من المدرسة الابتدائية (groep 7 و8)، يكون الملف دائمًا **صورة للحظة معينة**: فالاهتمامات والمهارات ما زالت تتطور.");

        Add("Method.Honest.Title",
            "Geen verzinsels, 100% gebaseerd op eigen antwoorden",
            "Nothing made up, 100% based on your own answers",
            "Nic zmyślonego, w 100% na podstawie własnych odpowiedzi",
            "Nimic inventat, 100% pe baza propriilor răspunsuri",
            "لا شيء مختلق، يستند 100% إلى الإجابات الشخصية");
        Add("Method.Honest.Body",
            "Elke uitkomst en tekst in Lobsy is direct terug te voeren op de antwoorden die de deelnemer zelf heeft gegeven. Lobsy verzint geen eigenschappen, diploma's, hobby's of ervaring. Waar antwoorden dicht bij elkaar liggen, benoemen we dat eerlijk in plaats van kunstmatige verschillen uit te vergroten.",
            "Every outcome and text in Lobsy can be traced directly to the answers the participant gave. Lobsy does not make up traits, diplomas, hobbies or experience. Where answers are close together, we say so honestly instead of magnifying artificial differences.",
            "Każdy wynik i tekst w Lobsy wynika bezpośrednio z odpowiedzi, których udzieliła dana osoba. Lobsy nie wymyśla cech, dyplomów, hobby ani doświadczenia. Gdy odpowiedzi są do siebie zbliżone, mówimy o tym uczciwie, zamiast wyolbrzymiać sztuczne różnice.",
            "Fiecare rezultat și text din Lobsy provine direct din răspunsurile date de participant. Lobsy nu inventează trăsături, diplome, hobby-uri sau experiență. Când răspunsurile sunt apropiate, spunem acest lucru onest, în loc să exagerăm diferențe artificiale.",
            "كل نتيجة ونص في Lobsy يعود مباشرة إلى الإجابات التي قدمها المشارك بنفسه. لا يختلق Lobsy صفات أو شهادات أو هوايات أو خبرات. وعندما تكون الإجابات متقاربة نذكر ذلك بصدق بدلًا من تضخيم فروق مصطنعة.");

        Add("Method.Improve.Title",
            "Hoe we blijven verbeteren richting formele validatie",
            "How we keep improving towards formal validation",
            "Jak wciąż się doskonalimy na drodze do formalnej walidacji",
            "Cum continuăm să îmbunătățim, spre validarea formală",
            "كيف نواصل التحسين نحو الاعتماد الرسمي");
        Add("Method.Improve.Lead",
            "We werken stap voor stap aan de verdere wetenschappelijke onderbouwing van Lobsy:",
            "Step by step we are working on the further scientific basis of Lobsy:",
            "Krok po kroku pracujemy nad dalszym naukowym uzasadnieniem Lobsy:",
            "Lucrăm pas cu pas la fundamentarea științifică a Lobsy:",
            "نعمل خطوة بخطوة على تعزيز الأساس العلمي لـ Lobsy:");
        Add("Method.Improve.Item1",
            "We gebruiken voorlopig **geen buitenlandse normtabellen**, maar duidelijke profielduiding op basis van iemands eigen antwoorden.",
            "For now we use **no foreign norm tables**, but a clear reading of the profile based on someone's own answers.",
            "Na razie **nie używamy zagranicznych tabel norm**, tylko jasnego opisu profilu na podstawie własnych odpowiedzi danej osoby.",
            "Deocamdată **nu folosim tabele de norme străine**, ci o interpretare clară a profilului pe baza propriilor răspunsuri.",
            "لا نستخدم حاليًا **جداول معايير أجنبية**، بل تفسيرًا واضحًا للملف بناءً على إجابات الشخص نفسه.");
        Add("Method.Improve.Item2",
            "Met volledig geanonimiseerde onderzoeksdata (zonder persoonsgegevens) toetsen we per doelgroep de betrouwbaarheid van elke schaal en bouwen we aan eigen Nederlandse referentiegroepen.",
            "With fully anonymised research data (without personal data) we test the reliability of every scale for each target group and build our own Dutch reference groups.",
            "Na podstawie w pełni zanonimizowanych danych badawczych (bez danych osobowych) sprawdzamy rzetelność każdej skali w każdej grupie docelowej i tworzymy własne holenderskie grupy odniesienia.",
            "Cu date de cercetare complet anonimizate (fără date personale) testăm fiabilitatea fiecărei scale pentru fiecare grup-țintă și construim propriile grupuri de referință olandeze.",
            "باستخدام بيانات بحثية مجهولة الهوية بالكامل (دون بيانات شخصية) نختبر موثوقية كل مقياس لكل فئة مستهدفة ونبني مجموعات مرجعية هولندية خاصة بنا.");
        Add("Method.Improve.Item3",
            "Op basis van deze data scherpen we vragen aan en werken we samen met experts uit de psychometrie aan vervolgstappen richting formele validatie.",
            "Based on this data we sharpen questions and work with experts in psychometrics on the next steps towards formal validation.",
            "Na podstawie tych danych dopracowujemy pytania i wspólnie z ekspertami w dziedzinie psychometrii pracujemy nad kolejnymi krokami w stronę formalnej walidacji.",
            "Pe baza acestor date îmbunătățim întrebările și lucrăm împreună cu experți în psihometrie la pașii următori spre validarea formală.",
            "بناءً على هذه البيانات نحسّن الأسئلة ونعمل مع خبراء في القياس النفسي على الخطوات التالية نحو الاعتماد الرسمي.");

        Add("Method.Contact.Body",
            "Heb je vragen over onze vragenlijsten, scoring of privacy? Neem gerust contact met ons op — we lichten onze aanpak graag persoonlijk toe.",
            "Do you have questions about our questionnaires, scoring or privacy? Feel free to contact us — we are happy to explain our approach in person.",
            "Masz pytania o nasze kwestionariusze, punktację lub prywatność? Skontaktuj się z nami — chętnie osobiście wyjaśnimy nasze podejście.",
            "Ai întrebări despre chestionarele, punctajele sau confidențialitatea noastră? Contactează-ne — îți explicăm cu plăcere abordarea noastră.",
            "هل لديك أسئلة عن استبياناتنا أو طريقة الاحتساب أو الخصوصية؟ تواصل معنا بكل سرور — يسعدنا أن نشرح نهجنا شخصيًا.");
        Add("Method.Contact.Cta", "Neem contact op", "Contact us", "Skontaktuj się", "Contactează-ne", "تواصل معنا");
    }
}
