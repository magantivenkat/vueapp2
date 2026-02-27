// Import all the flatpickr locales you need
import { French } from 'flatpickr/dist/l10n/fr.js';
import { Spanish } from 'flatpickr/dist/l10n/es.js';
import { German } from 'flatpickr/dist/l10n/de.js';
import { Italian } from 'flatpickr/dist/l10n/it.js';
import { Portuguese } from 'flatpickr/dist/l10n/pt.js';
import { Dutch } from 'flatpickr/dist/l10n/nl.js';

export const flatpickrLocales = {
  'fr': French,
  'es': Spanish,
  'de': German,
  'it': Italian,
  'pt': Portuguese,
  'nl': Dutch,
  'en': null
};

export const getLocale = (languageCode) => {
  return flatpickrLocales[languageCode] || null;
};