import base from "./reporting/allurerc.mjs";
import { resolve } from "node:path";

const awesome = base.plugins.awesome;
export default {
  ...base,
  name: "Engineering Lab · Pix",
  historyPath: resolve("artifacts/history/history.jsonl"),
  historyLimit: 30,
  plugins: {
    ...base.plugins,
    awesome: {
      ...awesome,
      options: { ...awesome.options, reportName: "Engineering Lab · Pix", groupBy: ["parentSuite", "suite", "subSuite"] },
    },
  },
};
