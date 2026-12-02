import { defineConfig } from "allure";

export default defineConfig({
  name: "Engineering Lab Pix",
  plugins: {
    awesome: {
      import: "@allurereport/plugin-awesome",
      options: {
        reportName: "Engineering Lab · Pix",
        reportLanguage: "en",
        groupBy: ["epic", "feature", "story"],
        singleFile: false,
      },
    },
  },
});
