// Règles pures du découpage des chiffres de dégâts (sans Unity, testées par tests/).
using System;
using System.Collections.Generic;

namespace EmeraudeCombat
{
    // Couleur du chiffre : celle que le jeu donne à un coup d'un seul type.
    public enum Category
    {
        Normal,    // blanc
        Weak,      // jaune : le monstre est faible à ce type
        Resistant, // gris : le monstre résiste ou est immunisé
    }

    public readonly struct DamagePart
    {
        public readonly Category Category;
        public readonly float Base;   // avant résistances (sert à ignorer les types absents du coup)
        public readonly float Amount; // après résistances, ce qui s'affiche

        public DamagePart(Category category, float baseAmount, float amount)
        {
            Category = category;
            Base = baseAmount;
            Amount = amount;
        }
    }

    public static class Rules
    {
        // En dessous, un type est considéré comme absent du coup.
        const float Present = 0.01f;

        // Le total affiché par le jeu et la somme de nos parts doivent concorder à ce seuil près,
        // sinon un autre mod a touché aux dégâts entre-temps : on laisse l'affichage d'origine.
        const float Tolerance = 0.05f;

        // Rend les parts à afficher, une par type qui inflige des dégâts, ou null pour garder le chiffre unique du jeu
        // (un seul type, ou total qui ne concorde pas). Un type réduit à 0 (immunité, coupe d'une hache sur une
        // créature) ne s'affiche pas : un « 0 » à côté du vrai chiffre se lit comme un bug.
        public static List<DamagePart> Split(IEnumerable<DamagePart> parts, float shownTotal)
        {
            var kept = new List<DamagePart>();
            float sum = 0f;
            foreach (var part in parts)
            {
                sum += part.Amount;
                if (part.Base < Present || part.Amount < Present)
                    continue;
                kept.Add(part);
            }
            if (kept.Count < 2)
                return null;
            if (Math.Abs(sum - shownTotal) > Tolerance + Math.Abs(shownTotal) * 0.001f)
                return null;
            return kept;
        }
    }
}
