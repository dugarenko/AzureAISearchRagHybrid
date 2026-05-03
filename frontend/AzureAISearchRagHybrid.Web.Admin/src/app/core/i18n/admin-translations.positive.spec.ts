import { ADMIN_TRANSLATIONS, AdminLocale } from './admin-translations';

describe('ADMIN_TRANSLATIONS - positive', () => {
  const locales = Object.keys(ADMIN_TRANSLATIONS) as AdminLocale[];
  const reference = locales[0];
  const referenceKeys = Object.keys(ADMIN_TRANSLATIONS[reference]).sort();

  it('should define translations for all locales', () => {
    expect(locales.length).toBeGreaterThan(1);
  });

  locales.forEach(locale => {
    describe(`locale "${locale}"`, () => {
      const keys = Object.keys(ADMIN_TRANSLATIONS[locale]).sort();

      it(`should have the same number of keys as "${reference}"`, () => {
        expect(keys.length).toBe(referenceKeys.length);
      });

      it(`should have exactly the same key names as "${reference}"`, () => {
        expect(keys).toEqual(referenceKeys);
      });
    });
  });
});
