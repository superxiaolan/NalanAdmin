import request from "@/config/axios/service";
export function GetResult() {
  return request({
    url: `https://nalan.local:19009/api/app/nue-get-info/info`,
    method: "get",
  });
}
