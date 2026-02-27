import Vue from 'vue'
import App from './App.vue'
import axios from 'axios'

Vue.config.productionTip = false
axios.defaults.headers.post['RequestVerificationToken'] = document.querySelector('[name="__RequestVerificationToken"]').value
axios.defaults.headers.put['RequestVerificationToken'] = document.querySelector('[name="__RequestVerificationToken"]').value
axios.defaults.headers.delete['RequestVerificationToken'] = document.querySelector('[name="__RequestVerificationToken"]').value

export default function() {
  if(document.getElementById("form-app")) {
    new Vue({
      render: h => h(App),
    }).$mount('#form-app')
  }
}

