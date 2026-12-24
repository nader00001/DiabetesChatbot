import { ChatResult } from '../models/models';

interface OfflineAnswer {
  keywords: string[];
  reponse: string;
  intention: string;
  emergency: boolean;
}

const ANSWERS: OfflineAnswer[] = [
  {
    keywords: ['هبوط', 'hypo', 'دوخة'],
    reponse:
      'ربي يحفظك. إذا حسيت بأعراض هبوط السكر (دوخة، عرق، رعشة)، قيس السكر في أقرب وقت. إذا كان السكر تحت 0.70 g/l، خوذ 15 غرام سكر سريع (نصف كاس عصير أو 3 قطع سكر) وعاود القيس بعد 15 دقيقة. إذا الحالة حرجة اطلب الإسعاف فورا.',
    intention: 'hypoglycemie',
    emergency: true,
  },
  {
    keywords: ['أكل', 'ناكل', 'repas', 'عشاء'],
    reponse:
      'بالنسبة للوجبات، من الأفضل اختيار وجبات غنية بالألياف (خضر، حبوب كاملة) مع بروتينات صحية والتقليل من السكريات البسيطة والمشروبات الغازية.',
    intention: 'nutrition',
    emergency: false,
  },
  {
    keywords: ['insuline', 'إنسولين', 'lantus', 'جرعة'],
    reponse: 'جرعات الإنسولين يجب احترامها بدقة حسب وصفة الطبيب المتابع، وعدم تغيير الجرعات دون استشارة طبية.',
    intention: 'traitement',
    emergency: false,
  },
];

const DEFAULT_ANSWER: OfflineAnswer = {
  keywords: [],
  reponse: 'ربي يحفظك. أنا المساعد الافتراضي متاع DiabèteCare. تنجم تسألني على السكري، العلاج، أو التغذية.',
  intention: 'general',
  emergency: false,
};

/** Réponse préparée à l'avance, utilisée quand le serveur est injoignable. */
export function createOfflineAnswer(question: string, sessionId: string | null): ChatResult {
  const text = question.toLowerCase();
  const answer = ANSWERS.find((a) => a.keywords.some((keyword) => text.includes(keyword))) ?? DEFAULT_ANSWER;

  return {
    sessionId: sessionId ?? `offline-${Date.now()}`,
    reponse: answer.reponse,
    intention: answer.intention,
    categories: [answer.intention],
    confiance: 0,
    emergency: answer.emergency,
    sources: ['Mode hors-ligne DiabèteCare'],
    timestamp: new Date().toISOString(),
  };
}
